using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace Surveillance.Web.Tests;

public class UiTestAuthStateProvider : AuthenticationStateProvider
{
    private readonly ClaimsPrincipal _user;

    public UiTestAuthStateProvider(string role = "Admin", int facilityId = 1)
    {
        _user = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "test-user"),
            new Claim(ClaimTypes.Name, "test-user"),
            new Claim(ClaimTypes.Role, role),
            new Claim("FacilityId", facilityId.ToString())
        }, "TestAuth"));
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
        => Task.FromResult(new AuthenticationState(_user));
}