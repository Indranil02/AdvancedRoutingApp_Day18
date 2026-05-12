using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AdvancedRoutingApp.Constraints
{
    public class GuidConstraint : IRouteConstraint
    {
        public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection)
        {
            if (values.TryGetValue(routeKey, out var value) && value != null)
            {
                [cite_start]// Logic to ensure the parameter is a valid GUID 
                return Guid.TryParse(value.ToString(), out _);
            }
            return false;
        }
    }
}