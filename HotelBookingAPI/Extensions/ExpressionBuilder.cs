using System.Linq.Expressions;

namespace HotelBookingAPI.Extensions
{
    public static class ExpressionBuilder
    {
        public static Expression<Func<T, bool>>? BuildFilterExpression<T>(string? filterBy, string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return null;

            var parameter = Expression.Parameter(typeof(T), "p");

            // Special case: search all for Service
            if (typeof(T).Name == "Service" && (string.IsNullOrEmpty(filterBy) || filterBy.ToLower() == "all"))
            {
                var lowered = searchTerm.ToLower();

                var nameExpr = BuildStringContainsExpression(parameter, "Name", lowered);
                var descExpr = BuildStringContainsExpression(parameter, "Description", lowered);
                var priceExpr = BuildToStringContainsExpression(parameter, "Price", lowered);

                Expression? combined = null;
                if (nameExpr != null) combined = nameExpr;
                if (descExpr != null) combined = combined != null ? Expression.OrElse(combined, descExpr) : descExpr;
                if (priceExpr != null) combined = combined != null ? Expression.OrElse(combined, priceExpr) : priceExpr;

                return combined != null ? Expression.Lambda<Func<T, bool>>(combined, parameter) : null;
            }

            if (string.IsNullOrEmpty(filterBy))
                return null;

            Expression? propertyAccess = parameter;
            foreach (var propertyName in filterBy.Split('.'))
            {
                propertyAccess = Expression.PropertyOrField(propertyAccess, propertyName);
                if (propertyAccess == null)
                    return null;
            }

            var propertyType = propertyAccess.Type;
            var underlyingType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

            object convertedSearchTerm;
            try
            {
                if (underlyingType == typeof(Guid))
                    convertedSearchTerm = Guid.Parse(searchTerm);
                else
                    convertedSearchTerm = Convert.ChangeType(searchTerm, underlyingType);
            }
            catch
            {
                return null;
            }

            var searchExpression = Expression.Constant(convertedSearchTerm, propertyType);

            Expression comparison = underlyingType == typeof(string)
                ? Expression.Call(propertyAccess, nameof(string.Contains), Type.EmptyTypes, searchExpression)
                : Expression.Equal(propertyAccess, searchExpression);

            return Expression.Lambda<Func<T, bool>>(comparison, parameter);
        }

        public static Func<IQueryable<T>, IOrderedQueryable<T>>? BuildOrderExpression<T>(string? orderBy, bool descending)
        {
            if (string.IsNullOrEmpty(orderBy))
                return null;

            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, orderBy);
            var lambda = Expression.Lambda<Func<T, object>>(Expression.Convert(property, typeof(object)), parameter);

            return descending
                ? q => q.OrderByDescending(lambda)
                : q => q.OrderBy(lambda);
        }

        public static Expression<Func<T, bool>>? CombineFilters<T>(
            Expression<Func<T, bool>>? filter1,
            Expression<Func<T, bool>>? filter2)
        {
            if (filter1 == null) return filter2;
            if (filter2 == null) return filter1;

            var parameter = Expression.Parameter(typeof(T), "x");

            var body = Expression.AndAlso(
                Expression.Invoke(filter1, parameter),
                Expression.Invoke(filter2, parameter)
            );

            return Expression.Lambda<Func<T, bool>>(body, parameter);
        }

        private static Expression? BuildStringContainsExpression(ParameterExpression parameter, string propertyName, string loweredSearchTerm)
        {
            var property = Expression.PropertyOrField(parameter, propertyName);
            if (property.Type != typeof(string)) return null;

            var toLower = Expression.Call(property, typeof(string).GetMethod("ToLower", Type.EmptyTypes)!);
            var constant = Expression.Constant(loweredSearchTerm);
            return Expression.Call(toLower, typeof(string).GetMethod("Contains", new[] { typeof(string) })!, constant);
        }

        private static Expression? BuildToStringContainsExpression(ParameterExpression parameter, string propertyName, string loweredSearchTerm)
        {
            var property = Expression.PropertyOrField(parameter, propertyName);
            var toString = Expression.Call(property, property.Type.GetMethod("ToString", Type.EmptyTypes)!);
            var toLower = Expression.Call(toString, typeof(string).GetMethod("ToLower", Type.EmptyTypes)!);
            var constant = Expression.Constant(loweredSearchTerm);
            return Expression.Call(toLower, typeof(string).GetMethod("Contains", new[] { typeof(string) })!, constant);
        }
    }
}
