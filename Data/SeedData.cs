using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;
using System.Linq;

namespace ClaimBasedAuth.Data
{
    public class SeedData
    {
        public static async Task InitializeUser(IServiceProvider service)
        {
            using var scope = service.CreateAsyncScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            var freeUser = await userManager.FindByEmailAsync("fazeel1@gmail.com");
            if (freeUser == null)
            {
                freeUser = new IdentityUser
                {
                    UserName = "fazeel1@gmail.com",
                    Email = "fazeel1@gmail.com",
                    EmailConfirmed = true
                };

                // Use a password that meets default Identity password requirements (has uppercase, digit, non-alphanumeric)
                var result = await userManager.CreateAsync(freeUser, "Test@123");
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException($"Failed to create user {freeUser.Email}: {string.Join("; ", result.Errors.Select(e => e.Description))}");
                }

                // Reload the user to ensure Id is present and tracked by the store
                freeUser = await userManager.FindByEmailAsync(freeUser.Email);

                var c1 = new Claim("UserType", "Free");
                await userManager.AddClaimAsync(freeUser, c1);
            }

            var premUser = await userManager.FindByEmailAsync("musab2@gmail.com");
            if (premUser == null)
            {
                premUser = new IdentityUser
                {
                    UserName = "musab2@gmail.com",
                    Email = "musab2@gmail.com",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(premUser, "Test@123");
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException($"Failed to create user {premUser.Email}: {string.Join("; ", result.Errors.Select(e => e.Description))}");
                }

                premUser = await userManager.FindByEmailAsync(premUser.Email);

                var c2 = new Claim("UserType", "Premium");
                await userManager.AddClaimAsync(premUser, c2);
            }
        }
    }
}