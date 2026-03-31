using Bookly.Service.Interfaces;
using System.Security.Claims;

namespace Bookly.Service
{
    public class HttpUserContext : IUserContext
    {
        private readonly IHttpContextAccessor accessor;

        public HttpUserContext(IHttpContextAccessor accessor)
        {
            this.accessor = accessor;
        }

        private ClaimsPrincipal User => accessor.HttpContext!.User;

        public long UserId => long.Parse(User.FindFirstValue("sub")!);

        public long? BranchId => long.TryParse(User.FindFirstValue("branchId"), out var id) ? id : null;

        public bool IsSuperuser => User.IsInRole("Superuser");

        public bool IsOperator => User.IsInRole("Operator");

        public bool IsClient => User.IsInRole("Client");
    }
}
