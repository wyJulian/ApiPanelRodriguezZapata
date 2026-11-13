using Domain.UserRoles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ApiPanelRodriguezZapata.Authorization
{
    [AttributeUsage(AttributeTargets.Class)]
    public class PageAccessAttribute : Attribute, IAsyncAuthorizationFilter
    {
        private readonly string[] _routes;

        public PageAccessAttribute(params string[] routes)
        {
            _routes = routes;
        }

        public bool ReadOpen { get; set; }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;
            if (user.Identity?.IsAuthenticated != true)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            if (ReadOpen && HttpMethods.IsGet(context.HttpContext.Request.Method))
            {
                return;
            }

            var userId = int.Parse(user.FindFirst("sub")!.Value);
            var access = await context.HttpContext.RequestServices.GetRequiredService<IUserRoleRepository>().GetAccessByUserIdAsync(userId);
            if (!access.IsAdmin && !_routes.Any(access.Routes.Contains))
            {
                context.Result = new ForbidResult();
            }
        }
    }
}
