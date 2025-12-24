using ClaimBasedAuth.Authorization.Requirements;
using ClaimBasedAuth.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using System.Security.Policy;

namespace ClaimBasedAuth.Authorization.Handlers
{
    public class EditProductHandler : AuthorizationHandler<EditProductRequirement, Product>
    {
        private readonly UserManager<IdentityUser> _userManager;
        public EditProductHandler(UserManager<IdentityUser> userMg) 
        {
            _userManager = userMg;
        }
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, EditProductRequirement requirement, Product p)
        {
           
            var user = await _userManager.GetUserAsync(context.User);
            if (user.Id == Convert.ToString(p.userId))
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail();
            }
        }

    }
}
