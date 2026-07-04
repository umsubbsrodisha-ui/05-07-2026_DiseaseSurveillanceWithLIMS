using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Surveillance.Domain.Entities;
using Surveillance.Infrastructure.Data;

namespace Surveillance.Infrastructure.Tests
{
    public static class IdentityTestHelper
    {
        public static UserManager<ApplicationUser> CreateUserManager(AppDbContext context)
        {
            var store = new UserStore<ApplicationUser>(context);

            return new UserManager<ApplicationUser>(
                store,
                Options.Create(new IdentityOptions()),
                new PasswordHasher<ApplicationUser>(),
                new List<IUserValidator<ApplicationUser>>
                {
                    new UserValidator<ApplicationUser>()
                },
                new List<IPasswordValidator<ApplicationUser>>
                {
                    new PasswordValidator<ApplicationUser>()
                },
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                null,
                NullLogger<UserManager<ApplicationUser>>.Instance);
        }

        public static RoleManager<IdentityRole> CreateRoleManager(AppDbContext context)
        {
            var store = new RoleStore<IdentityRole>(context);

            return new RoleManager<IdentityRole>(
                store,
                new List<IRoleValidator<IdentityRole>>
                {
                    new RoleValidator<IdentityRole>()
                },
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                NullLogger<RoleManager<IdentityRole>>.Instance);
        }
    }
}