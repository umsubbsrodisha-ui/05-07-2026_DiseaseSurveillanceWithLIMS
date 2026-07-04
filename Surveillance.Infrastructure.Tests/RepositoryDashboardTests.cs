using Microsoft.EntityFrameworkCore;
using Surveillance.Domain.Entities;
using Surveillance.Domain.Enums;
using Surveillance.Infrastructure.Repositories;

namespace Surveillance.Infrastructure.Tests;

public class RepositoryDashboardTests
{
    private static CaseRecord CreateCase(
        int facilityId,
        string diseaseName,
        CaseStatus status,
        DateTime onsetDate,
        bool isCommunicable = true)
    {
        return new CaseRecord
        {
            PatientName = "Test Patient",
            Phone = "9123456789",
            DiseaseId = 1,
            DiseaseName = diseaseName,
            DateOfBirth = DateTime.UtcNow.AddYears(-30),
            AddressOfPatient = "Test Address",
            OnsetDate = onsetDate,
            DateReported = onsetDate,
            CreatedDate = DateTime.UtcNow,
            IsCommunicable = isCommunicable,
            Status = status,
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
    }

    [Fact]
    public async Task GetCommunicableCaseCountAsync_Should_Count_Only_Communicable_Cases_From_Date()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var fromDate = DateTime.UtcNow.Date.AddDays(-7);

        using (var db = factory.CreateDbContext())
        {
            db.CaseRecords.AddRange(
                CreateCase(1, "Dengue", CaseStatus.Suspected, fromDate.AddDays(1), true),
                CreateCase(1, "Malaria", CaseStatus.Suspected, fromDate.AddDays(2), true),
                CreateCase(1, "Diabetes", CaseStatus.Suspected, fromDate.AddDays(2), false),
                CreateCase(1, "Dengue", CaseStatus.Suspected, fromDate.AddDays(-1), true)
            );

            await db.SaveChangesAsync();
        }

        var count = await repository.GetCommunicableCaseCountAsync(fromDate);

        Assert.Equal(2, count);
    }

    [Fact]
    public async Task GetConfirmedOutbreaksAsync_Should_Return_Groups_With_At_Least_Three_Confirmed_Cases()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var fromDate = DateTime.UtcNow.Date.AddDays(-7);

        using (var db = factory.CreateDbContext())
        {
            db.CaseRecords.AddRange(
                CreateCase(1, "Dengue", CaseStatus.Confirmed, fromDate.AddDays(1)),
                CreateCase(1, "Dengue", CaseStatus.Confirmed, fromDate.AddDays(2)),
                CreateCase(1, "Dengue", CaseStatus.Confirmed, fromDate.AddDays(3)),
                CreateCase(1, "Malaria", CaseStatus.Confirmed, fromDate.AddDays(1)),
                CreateCase(1, "Malaria", CaseStatus.Confirmed, fromDate.AddDays(2))
            );

            await db.SaveChangesAsync();
        }

        var result = await repository.GetConfirmedOutbreaksAsync(fromDate);

        Assert.Single(result);
        Assert.Equal("Dengue", result[0].DiseaseName);
        Assert.Equal("UCHC Unit-4", result[0].FacilityName);
        Assert.Equal(3, result[0].Count);
    }

    [Fact]
    public async Task GetSuspectedClustersAsync_Should_Return_Groups_With_At_Least_Five_Suspected_Cases()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var fromDate = DateTime.UtcNow.Date.AddDays(-7);

        using (var db = factory.CreateDbContext())
        {
            db.CaseRecords.AddRange(
                CreateCase(1, "Dengue", CaseStatus.Suspected, fromDate.AddDays(1)),
                CreateCase(1, "Dengue", CaseStatus.Suspected, fromDate.AddDays(2)),
                CreateCase(1, "Dengue", CaseStatus.Suspected, fromDate.AddDays(3)),
                CreateCase(1, "Dengue", CaseStatus.Suspected, fromDate.AddDays(4)),
                CreateCase(1, "Dengue", CaseStatus.Suspected, fromDate.AddDays(5)),
                CreateCase(1, "Malaria", CaseStatus.Suspected, fromDate.AddDays(1)),
                CreateCase(1, "Malaria", CaseStatus.Suspected, fromDate.AddDays(2))
            );

            await db.SaveChangesAsync();
        }

        var result = await repository.GetSuspectedClustersAsync(fromDate);

        Assert.Single(result);
        Assert.Equal("Dengue", result[0].DiseaseName);
        Assert.Equal(5, result[0].Count);
    }
}