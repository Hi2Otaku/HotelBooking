using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Extensions;

namespace HotelBookingAPI.Extensions
{
    public static class ODataExtensions
    {
    
        public static bool HasODataQueryOptions(this HttpRequest request)
        {
            return request.Query.Keys.Any(key =>
                key.StartsWith("$filter") ||
                key.StartsWith("$orderby") ||
                key.StartsWith("$top") ||
                key.StartsWith("$skip") ||
                key.StartsWith("$select") ||
                key.StartsWith("$expand") ||
                key.StartsWith("$count"));
        }

      
        public static ODataQueryOptions<T>? GetODataQueryOptions<T>(this HttpRequest request) where T : class
        {
            try
            {
                var odataFeature = request.HttpContext.ODataFeature();
                if (odataFeature != null)
                {
                    var path = odataFeature.Path;
                    var model = request.GetModel();
                    var queryContext = new ODataQueryContext(model, typeof(T), path);
                    return new ODataQueryOptions<T>(queryContext, request);
                }
            }
            catch
            {
            }

            return null;
        }
    }
}