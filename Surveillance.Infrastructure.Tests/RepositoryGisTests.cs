using Surveillance.Domain.Entities;
using Surveillance.Domain.Enums;
using Surveillance.Infrastructure.Repositories;

namespace Surveillance.Infrastructure.Tests;

public class RepositoryGisTests
{
    [Fact]
    public async Task GetCaseLocationsAsync_Should_Return_Only_Cases_With_Latitude_And_Longitude()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        using (var db = factory.CreateDbContext())
        {
            db.CaseRecords.AddRange(
                CreateCase(1, "Dengue", 20.2961, 85.8245),
                CreateCase(1, "Malaria", null, null)
            );

            await db.SaveChangesAsync();
        }

        var result = await repository.GetCaseLocationsAsync(
            DateTime.UtcNow.Date.AddDays(-1),
            DateTime.UtcNow.Date.AddDays(1));

        Assert.Single(result);
        Assert.Equal("Dengue", result[0].DiseaseName);
        Assert.Equal(20.2961, result[0].Latitude);
        Assert.Equal(85.8245, result[0].Longitude);
    }

    [Fact]
    public async Task GetCaseLocationsAsync_Should_Filter_By_DiseaseId()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        using (var db = factory.CreateDbContext())
        {
            db.CaseRecords.AddRange(
                CreateCase(1, "Dengue", 20.2961, 85.8245, diseaseId: 1),
                CreateCase(1, "Malaria", 21.0000, 86.0000, diseaseId: 2)
            );

            await db.SaveChangesAsync();
        }

        var result = await repository.GetCaseLocationsAsync(
            DateTime.UtcNow.Date.AddDays(-1),
            DateTime.UtcNow.Date.AddDays(1),
            diseaseId: 1);

        Assert.Single(result);
        Assert.Equal("Dengue", result[0].DiseaseName);
    }

    [Fact]
    public async Task GetWardCaseCountsAsync_Should_Group_By_Ward()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        using (var db = factory.CreateDbContext())
        {
            db.CaseRecords.AddRange(
                CreateCase(1, "Dengue", 20.1, 85.1, ward: "10"),
                CreateCase(1, "Malaria", 20.2, 85.2, ward: "10"),
                CreateCase(1, "Dengue", 20.3, 85.3, ward: "11")
            );

            await db.SaveChangesAsync();
        }

        var result = await repository.GetWardCaseCountsAsync(
            DateTime.UtcNow.Date.AddDays(-1),
            DateTime.UtcNow.Date.AddDays(1));

        Assert.Contains(result, x => x.WardNo == "W10" && x.CaseCount == 2);
        Assert.Contains(result, x => x.WardNo == "W11" && x.CaseCount == 1);
    }

    [Fact]
    public async Task GetWardCaseCountsAsync_Should_Filter_By_DiseaseId()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        using (var db = factory.CreateDbContext())
        {
            db.CaseRecords.AddRange(
                CreateCase(1, "Dengue", 20.1, 85.1, ward: "10", diseaseId: 1),
                CreateCase(1, "Malaria", 20.2, 85.2, ward: "10", diseaseId: 2)
            );

            await db.SaveChangesAsync();
        }

        var result = await repository.GetWardCaseCountsAsync(
            DateTime.UtcNow.Date.AddDays(-1),
            DateTime.UtcNow.Date.AddDays(1),
            diseaseId: 1);

        Assert.Single(result);
        Assert.Equal("W10", result[0].WardNo);
        Assert.Equal(1, result[0].CaseCount);
    }

    private static CaseRecord CreateCase(
        int facilityId,
        string diseaseName,
        double? latitude,
        double? longitude,
        string ward = "10",
        int diseaseId = 1)
    {
        return new CaseRecord
        {
            PatientName = "GIS Patient",
            Phone = "9123456789",
            DiseaseId = diseaseId,
            DiseaseName = diseaseName,
            DateOfBirth = DateTime.UtcNow.AddYears(-30),
            AddressOfPatient = "GIS Address",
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
            Ward = ward,
            City = "Bhubaneswar",
            District = "Khordha",
            State = "Odisha",
            Pincode = "751001",
            Latitude = latitude,
            Longitude = longitude
        };
    }
}