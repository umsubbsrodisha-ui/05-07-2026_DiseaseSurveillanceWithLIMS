using Surveillance.Domain.Entities;
using Surveillance.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Surveillance.Infrastructure.Tests
{
    public class IdentitySeederTests
    {

        [Fact]
        public async Task SeedAsync_Should_Create_All_Roles()
        {
            var factory = new TestDbContextFactory();

            using var context = factory.CreateDbContext();

            var userManager = IdentityTestHelper.CreateUserManager(context);
            var roleManager = IdentityTestHelper.CreateRoleManager(context);

            await IdentitySeeder.SeedAsync(
                userManager,
                roleManager,
                context);

            Assert.True(await roleManager.RoleExistsAsync("Admin"));
            Assert.True(await roleManager.RoleExistsAsync("Analyst"));
            Assert.True(await roleManager.RoleExistsAsync("DEO"));
            Assert.True(await roleManager.RoleExistsAsync("MO"));
            Assert.True(await roleManager.RoleExistsAsync("LT"));
            Assert.True(await roleManager.RoleExistsAsync("MB"));
        }

        [Fact]
        public async Task SeedAsync_Should_Create_Admin_User()
        {
            var factory = new TestDbContextFactory();
            using var context = factory.CreateDbContext();

            var userManager = IdentityTestHelper.CreateUserManager(context);
            var roleManager = IdentityTestHelper.CreateRoleManager(context);

            await IdentitySeeder.SeedAsync(
                userManager,
                roleManager,
                context);

            var admin =
                await userManager.FindByNameAsync("admin");

            Assert.NotNull(admin);
            Assert.Equal("admin@umsu.com", admin!.Email);

            var roles =
                await userManager.GetRolesAsync(admin);

            Assert.Contains("Admin", roles);
        }


        [Fact]
        public async Task SeedAsync_Should_Create_Analyst_User()
        {
            var factory = new TestDbContextFactory();
            using var context = factory.CreateDbContext();

            var userManager = IdentityTestHelper.CreateUserManager(context);
            var roleManager = IdentityTestHelper.CreateRoleManager(context);

            await IdentitySeeder.SeedAsync(
                userManager,
                roleManager,
                context);

            var analyst =
                await userManager.FindByNameAsync("analyst");

            Assert.NotNull(analyst);

            var roles =
                await userManager.GetRolesAsync(analyst!);

            Assert.Contains("Analyst", roles);
        }



        [Fact]
        public async Task SeedAsync_Should_Create_Facility_Based_Users()
        {
            var factory = new TestDbContextFactory();
            using var context = factory.CreateDbContext();

          
            context.Facilities.Add(new Facility
            {
                Id = 999,
                FacilityName = "Test Facility",
                FacilityAddress = "Test Address"
            });

            await context.SaveChangesAsync();

            var userManager = IdentityTestHelper.CreateUserManager(context);
            var roleManager = IdentityTestHelper.CreateRoleManager(context);

            await IdentitySeeder.SeedAsync(
                userManager,
                roleManager,
                context);

            Assert.NotNull(
                await userManager.FindByNameAsync("deo_999"));

            Assert.NotNull(
                await userManager.FindByNameAsync("mo_999"));

            Assert.NotNull(
                await userManager.FindByNameAsync("lt_999"));

            Assert.NotNull(
                await userManager.FindByNameAsync("mb_999"));
        }



        [Fact]
        public async Task SeedAsync_Should_Be_Idempotent()
        {
            var factory = new TestDbContextFactory();
            using var context = factory.CreateDbContext();

            var userManager = IdentityTestHelper.CreateUserManager(context);
            var roleManager = IdentityTestHelper.CreateRoleManager(context);

            await IdentitySeeder.SeedAsync(
                userManager,
                roleManager,
                context);

            await IdentitySeeder.SeedAsync(
                userManager,
                roleManager,
                context);

            var admins =
                userManager.Users
                    .Count(x => x.UserName == "admin");

            Assert.Equal(1, admins);
        }













    }
}
