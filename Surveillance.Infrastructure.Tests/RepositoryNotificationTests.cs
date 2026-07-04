using Microsoft.EntityFrameworkCore;
using Surveillance.Domain.Entities;
using Surveillance.Domain.Enums;
using Surveillance.Infrastructure.Repositories;

namespace Surveillance.Infrastructure.Tests;

public class RepositoryNotificationTests
{
    [Fact]
    public async Task AddNotificationAsync_Should_Create_Notification()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var caseId = await CreateCaseAsync(factory, 1, "Dengue");

        await repository.AddNotificationAsync(new Notification
        {
            FacilityId = 1,
            CaseRecordId = caseId,
            DiseaseName = "Dengue",
            Type = NotificationType.NewCase,
            Timestamp = DateTime.UtcNow,
            IsChecked = false
        });

        using var db = factory.CreateDbContext();

        Assert.Equal(1, await db.Notifications.CountAsync());
    }

    [Fact]
    public async Task GetAllNotificationsAsync_Should_Return_Notifications_In_Descending_Order()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var oldCaseId = await CreateCaseAsync(factory, 1, "Dengue Old");
        var newCaseId = await CreateCaseAsync(factory, 1, "Dengue New");

        using (var db = factory.CreateDbContext())
        {
            db.Notifications.AddRange(
                new Notification
                {
                    FacilityId = 1,
                    CaseRecordId = oldCaseId,
                    DiseaseName = "Dengue Old",
                    Type = NotificationType.NewCase,
                    Timestamp = DateTime.UtcNow.AddMinutes(-10),
                    IsChecked = false
                },
                new Notification
                {
                    FacilityId = 1,
                    CaseRecordId = newCaseId,
                    DiseaseName = "Dengue New",
                    Type = NotificationType.ConfirmedPositive,
                    Timestamp = DateTime.UtcNow,
                    IsChecked = true
                });

            await db.SaveChangesAsync();
        }

        var result = await repository.GetAllNotificationsAsync();

        Assert.Equal(2, result.Count);
        Assert.True(result[0].Timestamp > result[1].Timestamp);
        Assert.Equal("Dengue New", result[0].DiseaseName);
    }

    [Fact]
    public async Task GetNotificationsForUserAsync_Should_Return_User_Notifications_From_Last_30_Days()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var caseId = await CreateCaseAsync(factory, 1, "Dengue");

        using (var db = factory.CreateDbContext())
        {
            db.Users.Add(new ApplicationUser
            {
                Id = "user-1",
                UserName = "user1@test.com",
                Email = "user1@test.com"
            });

            var notification = new Notification
            {
                FacilityId = 1,
                CaseRecordId = caseId,
                DiseaseName = "Dengue",
                Type = NotificationType.NewCase,
                Timestamp = DateTime.UtcNow,
                IsChecked = false
            };

            db.Notifications.Add(notification);
            await db.SaveChangesAsync();

            db.NotificationRecipients.Add(new NotificationRecipient
            {
                NotificationId = notification.Id,
                UserId = "user-1",
                IsRead = false
            });

            await db.SaveChangesAsync();
        }

        var result = await repository.GetNotificationsForUserAsync("user-1");

        Assert.Single(result);
        Assert.Equal("Dengue", result[0].DiseaseName);
        Assert.False(result[0].IsChecked);
    }

    [Fact]
    public async Task MarkNotificationsReadForUserAsync_Should_Mark_Recipients_As_Read()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var caseId = await CreateCaseAsync(factory, 1, "Dengue");
        int notificationId;

        using (var db = factory.CreateDbContext())
        {
            db.Users.Add(new ApplicationUser
            {
                Id = "user-1",
                UserName = "user1@test.com",
                Email = "user1@test.com"
            });

            var notification = new Notification
            {
                FacilityId = 1,
                CaseRecordId = caseId,
                DiseaseName = "Dengue",
                Type = NotificationType.NewCase,
                Timestamp = DateTime.UtcNow,
                IsChecked = false
            };

            db.Notifications.Add(notification);
            await db.SaveChangesAsync();

            notificationId = notification.Id;

            db.NotificationRecipients.Add(new NotificationRecipient
            {
                NotificationId = notificationId,
                UserId = "user-1",
                IsRead = false
            });

            await db.SaveChangesAsync();
        }

        await repository.MarkNotificationsReadForUserAsync(
            "user-1",
            new List<int> { notificationId });

        using var verifyDb = factory.CreateDbContext();

        var recipient = await verifyDb.NotificationRecipients.FirstAsync();

        Assert.True(recipient.IsRead);
        Assert.NotNull(recipient.ReadAt);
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
}