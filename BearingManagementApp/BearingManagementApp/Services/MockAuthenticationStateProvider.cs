using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace BearingManagementApp.Server.Services
{
    public class MockAuthenticationStateProvider : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            // 1. Create fake claims for the user
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, "TestUser"),
                new Claim(ClaimTypes.Email, "test@example.com"),
                new Claim(ClaimTypes.Role, "Admin")
            };

            // 2. Create an identity. "MockAuth" specifies the authentication type.
            // If this string is null or empty, the user counts as Anonymous.
            var identity = new ClaimsIdentity(claims, "MockAuth");

            var user = new ClaimsPrincipal(identity);

            // 3. Return the state
            return Task.FromResult(new AuthenticationState(user));
        }
    }
}
