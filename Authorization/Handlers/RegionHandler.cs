//using ClaimBasedAuth.Authorization.Requirements;
//using Microsoft.AspNetCore.Authorization;

//namespace ClaimBasedAuth.Authorization.Handlers
//{
//    public class RegionHandler: AuthorizationHandler<RegionRequirement>
//    {
//        private readonly IAuthorizationHandler _authorizationHandler;

//        public RegionHandler(IAuthorizationHandler auth)
//        {
//            _authorizationHandler = auth;
//        }
//        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, RegionRequirement requirement)
//        {
//            var regionClaim = context.User.FindFirst(user => user.Type == "Free").Value;
//            if (regionClaim == "Pakistan")
//            {
//                context.Succeed(requirement);
//            }
//            return Task.CompletedTask;

//        }
//    }
//}
