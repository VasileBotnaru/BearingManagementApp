using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace BearingManagementApp.Client.Services
{
    public class MockAuthenticationStateProvider : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            // Define your fake claims
            var claims = new[]
            {
            new Claim(ClaimTypes.Name, "DeveloperUser"),
            new Claim(ClaimTypes.Email, "dev@example.com"),
            new Claim(ClaimTypes.Role, "Admin")
        };

            // Specifying "MockAuth" means the user is officially logged in.
            var identity = new ClaimsIdentity(claims, "MockAuth");
            var user = new ClaimsPrincipal(identity);

            return Task.FromResult(new AuthenticationState(user));
        }
    }
}
