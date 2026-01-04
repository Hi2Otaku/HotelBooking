using HotelBookingAPI.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Linq.Dynamic.Core;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using HotelBookingAPI.Models.Other;
using System.Reflection;

namespace HotelBookingAPI.Persistence
{
    public class GenericRepository<T>(DbContext context) : IGenericRepository<T> where T : class
    {
        private readonly DbSet<T> _dbSet = context.Set<T>();

        public async Task<T?> GetByIdAsync(object id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<List<T>> GetAllWhereAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }
        public async Task<T?> GetSingleWhereAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.FirstOrDefaultAsync(predicate);
        }

        // Example usage: _repository.GetPagedAsync(x => x.Name.Contains("Memaybeo"), q => q.OrderByDescending(x => x.DateCreated)); 
        public async Task<(IEnumerable<T> Items, int TotalCount)> GetAllAsync(
            Expression<Func<T, bool>>? filter = null, 
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
        {
            IQueryable<T> query = _dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            var totalCount = await query.CountAsync();

            if (orderBy != null)
            {
                query = orderBy(query);
            }

            var items = await query
                .ToListAsync();

            return (items, totalCount);
        }

        // Example usage: _repository.GetPagedAsync(1, 10, x => x.Name.Contains("Memaybeo"), e => e.OrderByDescending(x => x.DateCreated)); 
        public async Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(
            int page = 1 ,
            int size = 10, 
            Expression<Func<T, bool>>? filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
        {
            IQueryable<T> query = _dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            var totalCount = await query.CountAsync();

            if (orderBy != null)
            {
                query = orderBy(query);
            }

            var items = await query
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();

            return (items, totalCount);
        }

        // Example usage: _repository.CountAsync(x => x.Name.Contains("Memaybeo")); 
        public async Task<int> CountAsync(Expression<Func<T, bool>>? filter = null)
        {
            return filter != null ? await _dbSet.CountAsync(filter) : await _dbSet.CountAsync();
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public async Task AddRangeAsync(IEnumerable<T> entities)
        {
            await _dbSet.AddRangeAsync(entities);
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await Task.CompletedTask;
        }

        public async Task UpdateRangeAsync(IEnumerable<T> entities)
        {
            _dbSet.UpdateRange(entities);
            await Task.CompletedTask;
        }


        public async Task DeleteAsync(object id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
            }

            return;
        }

        public async Task DeleteRangeAsync(IEnumerable<T> entities)
        {
            _dbSet.RemoveRange(entities);
            await Task.CompletedTask;
        }

        public async Task DeleteWhereAsync(Expression<Func<T, bool>> filter)
        {
            var entities = await _dbSet.Where(filter).ToListAsync();
            if (entities.Count != 0)
            {
                _dbSet.RemoveRange(entities);
            }
        }
        public async Task<List<T>> Search(ItemSearchFilter itemSearchFilter)
        {
            IQueryable<T> query = _dbSet;

            var whereClauses = new List<string>();
            var parameters = new List<object>();

            // Keyword search (search all string fields)
            if (!string.IsNullOrWhiteSpace(itemSearchFilter.Keyword))
            {
                var stringProps = typeof(T).GetProperties()
                    .Where(p => p.PropertyType == typeof(string))
                    .Select(p => p.Name)
                    .ToList();

                if (stringProps.Any())
                {
                    var keywordPredicate = string.Join(" || ",
                        stringProps.Select(p => $"{p}.Contains(@{parameters.Count})"));
                    whereClauses.Add($"({keywordPredicate})");
                    parameters.Add(itemSearchFilter.Keyword);
                }
            }

            //// Add Status if exists in T
            //if (!string.IsNullOrEmpty(itemSearchFilter.Status) && PropertyExists("Status"))
            //{
            //    whereClauses.Add($"Status == @{parameters.Count}");
            //    parameters.Add(itemSearchFilter.Status);
            //}

            //// CreatedDate range
            //if (itemSearchFilter.FromDate.HasValue && PropertyExists("CreatedDate"))
            //{
            //    whereClauses.Add($"CreatedDate >= @{parameters.Count}");
            //    parameters.Add(itemSearchFilter.FromDate.Value);
            //}

            //if (itemSearchFilter.ToDate.HasValue && PropertyExists("CreatedDate"))
            //{
            //    whereClauses.Add($"CreatedDate <= @{parameters.Count}");
            //    parameters.Add(itemSearchFilter.ToDate.Value);
            //}

            //// Price range
            //if (itemSearchFilter.FromPrice.HasValue && PropertyExists("Price"))
            //{
            //    whereClauses.Add($"Price >= @{parameters.Count}");
            //    parameters.Add(itemSearchFilter.FromPrice.Value);
            //}
            //if (itemSearchFilter.ToPrice.HasValue && PropertyExists("Price"))
            //{
            //    whereClauses.Add($"Price <= @{parameters.Count}");
            //    parameters.Add(itemSearchFilter.ToPrice.Value);
            //}

            //// Combine and apply filter
            //if (whereClauses.Any())
            //{
            //    var finalPredicate = string.Join(" AND ", whereClauses);
            //    query = query.Where(finalPredicate, parameters.ToArray());
            //}

            return await query.ToListAsync();
        }

        private bool PropertyExists(string propertyName)
        {
            return typeof(T).GetProperty(propertyName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance) != null;
        }

    }
}
