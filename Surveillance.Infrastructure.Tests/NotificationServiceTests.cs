using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Moq;
using Surveillance.Domain.Entities;
using Surveillance.Domain.Enums;
using Surveillance.Infrastructure.Data;
using Surveillance.Infrastructure.Hubs;
using Surveillance.Infrastructure.Services;
using System.Timers;

namespace Surveillance.Infrastructure.Tests;

public class NotificationServiceTests
{
    [Fact]
    public async Task SendNotification_Should_Do_Nothing_When_Case_Does_Not_Exist()
    {
        var factory = new TestDbContextFactory();
        var service = CreateService(factory, out _);

        await service.SendNotification(999999, NotificationType.NewCase);

        using var db = factory.CreateDbContext();

        Assert.Empty(db.Notifications);
    }

    [Fact]
    public async Task SendNotification_Should_Create_Notification_And_Global_Recipients()
    {
        var factory = new TestDbContextFactory();
        var service = CreateService(factory, out var clientProxyMock);

        var caseId = await CreateCaseAsync(factory, facilityId: 1, diseaseName: "Dengue");

        await CreateUserInRoleAsync(factory, "admin-user", "Admin", facilityId: null);
        await CreateUserInRoleAsync(factory, "analyst-user", "Analyst", facilityId: null);

        await service.SendNotification(caseId, NotificationType.NewCase);

        using var db = factory.CreateDbContext();

        var notification = await db.Notifications.SingleAsync();

        Assert.Equal(caseId, notification.CaseRecordId);
        Assert.Equal(1, notification.FacilityId);
        Assert.Equal("Dengue", notification.DiseaseName);
        Assert.Equal(NotificationType.NewCase, notification.Type);
        Assert.False(notification.IsChecked);

        var recipients = await db.NotificationRecipients
            .Where(x => x.NotificationId == notification.Id)
            .ToListAsync();

        Assert.Equal(2, recipients.Count);
        Assert.Contains(recipients, x => x.UserId == "admin-user");
        Assert.Contains(recipients, x => x.UserId == "analyst-user");

        clientProxyMock.Verify(
            x => x.SendCoreAsync(
                "ReceiveNotification",
                It.Is<object[]>(args =>
                    (int)args[0] == notification.Id &&
                    args[1].ToString() == NotificationType.NewCase.ToString() &&
                    args[2].ToString() == "Dengue"),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task SendNotification_Should_Not_Create_Duplicate_Notification()
    {
        var factory = new TestDbContextFactory();
        var service = CreateService(factory, out _);

        var caseId = await CreateCaseAsync(factory, facilityId: 1, diseaseName: "Dengue");

        await service.SendNotification(caseId, NotificationType.NewCase);
        await service.SendNotification(caseId, NotificationType.NewCase);

        using var db = factory.CreateDbContext();

        Assert.Single(db.Notifications);
    }

    [Fact]
    public async Task SendFacilityNotification_Should_Create_Facility_Recipients_For_Selected_Roles()
    {
        var factory = new TestDbContextFactory();
        var service = CreateService(factory, out var clientProxyMock);

        var caseId = await CreateCaseAsync(factory, facilityId: 1, diseaseName: "Dengue");

        await CreateUserInRoleAsync(factory, "lt-user", "LT", facilityId: 1);
        await CreateUserInRoleAsync(factory, "mb-user", "MB", facilityId: 1);
        await CreateUserInRoleAsync(factory, "mo-user", "MO", facilityId: 1);
        await CreateUserInRoleAsync(factory, "other-facility-lt", "LT", facilityId: 2);

        await service.SendFacilityNotification(
            caseId,
            1,
            NotificationType.NewCase,
            "LT",
            "MB",
            "MO");

        using var db = factory.CreateDbContext();

        var notification = await db.Notifications.SingleAsync();

        var recipients = await db.NotificationRecipients
            .Where(x => x.NotificationId == notification.Id)
            .ToListAsync();

        Assert.Equal(3, recipients.Count);
        Assert.Contains(recipients, x => x.UserId == "lt-user");
        Assert.Contains(recipients, x => x.UserId == "mb-user");
        Assert.Contains(recipients, x => x.UserId == "mo-user");
        Assert.DoesNotContain(recipients, x => x.UserId == "other-facility-lt");

        clientProxyMock.Verify(
            x => x.SendCoreAsync(
                "ReceiveNotification",
                It.IsAny<object[]>(),
                It.IsAny<CancellationToken>()),
            Times.Exactly(3));
    }

    [Fact]
    public async Task SendFacilityNotification_Should_Not_Create_Duplicate_Recipients()
    {
        var factory = new TestDbContextFactory();
        var service = CreateService(factory, out _);

        var caseId = await CreateCaseAsync(factory, facilityId: 1, diseaseName: "Dengue");

        await CreateUserInRoleAsync(factory, "lt-user", "LT", facilityId: 1);

        await service.SendFacilityNotification(
            caseId,
            1,
            NotificationType.NewCase,
            "LT");

        await service.SendFacilityNotification(
            caseId,
            1,
            NotificationType.NewCase,
            "LT");

        using var db = factory.CreateDbContext();

        var notification = await db.Notifications.SingleAsync();

        var recipients = await db.NotificationRecipients
            .Where(x => x.NotificationId == notification.Id)
            .ToListAsync();

        Assert.Single(recipients);
        Assert.Equal("lt-user", recipients[0].UserId);
    }

    [Fact]
    public async Task SendFacilityNotification_Should_Ignore_Unknown_Role_For_Hub_Group_But_Still_Not_Fail()
    {
        var factory = new TestDbContextFactory();
        var service = CreateService(factory, out var clientProxyMock);

        var caseId = await CreateCaseAsync(factory, facilityId: 1, diseaseName: "Dengue");

        await service.SendFacilityNotification(
            caseId,
            1,
            NotificationType.NewCase,
            "UNKNOWN");

        using var db = factory.CreateDbContext();

        Assert.Single(db.Notifications);

        clientProxyMock.Verify(
            x => x.SendCoreAsync(
                It.IsAny<string>(),
                It.IsAny<object[]>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task SendSurveillanceLabResultNotification_Should_Set_LabResultId()
    {
        var factory = new TestDbContextFactory();
        var service = CreateService(factory, out _);

        var caseId = await CreateCaseAsync(factory, facilityId: 1, diseaseName: "Dengue");
        var labResultId = Guid.NewGuid();

        await service.SendSurveillanceLabResultNotification(
            caseId,
            NotificationType.ConfirmedPositive,
            labResultId);

        using var db = factory.CreateDbContext();

        var notification = await db.Notifications.SingleAsync();

        Assert.Equal(labResultId, notification.LabResultId);
        Assert.Equal(NotificationType.ConfirmedPositive, notification.Type);
    }

    [Fact]
    public async Task SendFacilityLabResultNotification_Should_Set_LabResultId_And_Create_Facility_Recipients()
    {
        var factory = new TestDbContextFactory();
        var service = CreateService(factory, out _);

        var caseId = await CreateCaseAsync(factory, facilityId: 1, diseaseName: "Dengue");
        var labResultId = Guid.NewGuid();

        await CreateUserInRoleAsync(factory, "mo-user", "MO", facilityId: 1);

        await service.SendFacilityLabResultNotification(
            caseId,
            1,
            NotificationType.ConfirmedPositive,
            labResultId,
            "MO");

        using var db = factory.CreateDbContext();

        var notification = await db.Notifications.SingleAsync();

        Assert.Equal(labResultId, notification.LabResultId);

        var recipient = await db.NotificationRecipients.SingleAsync();

        Assert.Equal("mo-user", recipient.UserId);
        Assert.Equal(notification.Id, recipient.NotificationId);
    }

    [Fact]
    public async Task SendSurveillanceLabResultNotification_Should_Update_Existing_Notification_With_LabResultId()
    {
        var factory = new TestDbContextFactory();
        var service = CreateService(factory, out _);

        var caseId = await CreateCaseAsync(factory, facilityId: 1, diseaseName: "Dengue");

        await service.SendNotification(caseId, NotificationType.ConfirmedPositive);

        var labResultId = Guid.NewGuid();

        await service.SendSurveillanceLabResultNotification(
            caseId,
            NotificationType.ConfirmedPositive,
            labResultId);

        using var db = factory.CreateDbContext();

        var notification = await db.Notifications.SingleAsync();

        Assert.Equal(labResultId, notification.LabResultId);
    }

    [Fact]
    public async Task MarkAsChecked_Should_Update_Notification()
    {
        var factory = new TestDbContextFactory();
        var service = CreateService(factory, out _);

        var caseId = await CreateCaseAsync(factory, facilityId: 1, diseaseName: "Dengue");

        await service.SendNotification(caseId, NotificationType.NewCase);

        using (var db = factory.CreateDbContext())
        {
            var notificationId = await db.Notifications
                .Select(x => x.Id)
                .SingleAsync();

            await service.MarkAsChecked(notificationId);
        }

        using var verifyDb = factory.CreateDbContext();

        var notification = await verifyDb.Notifications.SingleAsync();

        Assert.True(notification.IsChecked);
    }

    [Fact]
    public async Task MarkAsChecked_Should_Do_Nothing_When_Notification_Not_Found()
    {
        var factory = new TestDbContextFactory();
        var service = CreateService(factory, out _);

        await service.MarkAsChecked(999999);

        using var db = factory.CreateDbContext();

        Assert.Empty(db.Notifications);
    }

    [Fact]
    public async Task NotifyDashboardUpdate_Should_Send_DashboardUpdated()
    {
        var factory = new TestDbContextFactory();
        var service = CreateService(factory, out var clientProxyMock);

        await service.NotifyDashboardUpdate();

        clientProxyMock.Verify(
            x => x.SendCoreAsync(
                "DashboardUpdated",
                It.IsAny<object[]>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    private static NotificationService CreateService(
        TestDbContextFactory factory,
        out Mock<IClientProxy> clientProxyMock)
    {
        clientProxyMock = new Mock<IClientProxy>();

        clientProxyMock
            .Setup(x => x.SendCoreAsync(
                It.IsAny<string>(),
                It.IsAny<object[]>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var clientsMock = new Mock<IHubClients>();

        clientsMock
            .Setup(x => x.Group(It.IsAny<string>()))
            .Returns(clientProxyMock.Object);

        var hubContextMock = new Mock<IHubContext<NotificationHub>>();

        hubContextMock
            .SetupGet(x => x.Clients)
            .Returns(clientsMock.Object);

        return new NotificationService(
            hubContextMock.Object,
            factory);
    }

    private static async Task<int> CreateCaseAsync(
        TestDbContextFactory factory,
        int facilityId,
        string diseaseName)
    {
        using var db = factory.CreateDbContext();

        var caseRecord = new CaseRecord
        {
            PatientName = "John Doe",
            Phone = "9123456789",
            DiseaseId = 1,
            DiseaseName = diseaseName,
            DateOfBirth = DateTime.UtcNow.AddYears(-30),
            AddressOfPatient = "Unit 4, Ward 10",
            OnsetDate = DateTime.UtcNow.Date,
            DateReported = DateTime.UtcNow.Date,
            CreatedDate = DateTime.UtcNow,
            IsCommunicable = true,
            Status = CaseStatus.Suspected,
            FacilityId = facilityId,
            UserId = "test-user",
            Gender = "M",
            HouseNoOrStreet = "H1",
            Locality = "Locality",
            Ward = "10",
            City = "Bhubaneswar",
            District = "Khordha",
            State = "Odisha",
            Pincode = "751001"
        };

        db.CaseRecords.Add(caseRecord);
        await db.SaveChangesAsync();

        return caseRecord.Id;
    }

    private static async Task CreateUserInRoleAsync(
        TestDbContextFactory factory,
        string userId,
        string roleName,
        int? facilityId)
    {
        using var db = factory.CreateDbContext();

        var roleId = $"role-{roleName}";

        if (!await db.Roles.AnyAsync(x => x.Id == roleId))
        {
            db.Roles.Add(new IdentityRole
            {
                Id = roleId,
                Name = roleName,
                NormalizedName = roleName.ToUpperInvariant()
            });
        }

        if (!await db.Users.AnyAsync(x => x.Id == userId))
        {
            db.Users.Add(new ApplicationUser
            {
                Id = userId,
                UserName = $"{userId}@test.com",
                NormalizedUserName = $"{userId}@test.com".ToUpperInvariant(),
                Email = $"{userId}@test.com",
                NormalizedEmail = $"{userId}@test.com".ToUpperInvariant(),
                FacilityId = facilityId
            });
        }

        if (!await db.UserRoles.AnyAsync(x =>
                x.UserId == userId &&
                x.RoleId == roleId))
        {
            db.UserRoles.Add(new IdentityUserRole<string>
            {
                UserId = userId,
                RoleId = roleId
            });
        }

        await db.SaveChangesAsync();
    }
}