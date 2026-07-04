using Surveillance.Domain.Entities;
using Surveillance.Domain.Enums;
using Surveillance.Infrastructure.Repositories;

namespace Surveillance.Infrastructure.Tests;

public class RepositoryFacilityTests
{
    [Fact]
    public async Task GetFacilityByIdAsync_Should_Return_All_Facilities_Info_When_Id_Is_Zero()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var result = await repository.GetFacilityByIdAsync(0);

        Assert.NotNull(result);
        Assert.Equal("All Facilities", result!.FacilityName);
        Assert.Equal("System Wide View", result.FacilityAddress);
    }

    [Fact]
    public async Task GetFacilityByIdAsync_Should_Return_Facility_When_Found()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var result = await repository.GetFacilityByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("UCHC Unit-4", result!.FacilityName);
    }

    [Fact]
    public async Task GetFacilityByIdAsync_Should_Return_Null_When_Not_Found()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var result = await repository.GetFacilityByIdAsync(999999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetFacilityStatsAsync_Should_Return_TotalCases_Per_Facility()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var fromDate = DateTime.UtcNow.Date.AddDays(-7);

        using (var db = factory.CreateDbContext())
        {
            db.CaseRecords.AddRange(
                CreateCase(1, "Dengue", fromDate.AddDays(1), true),
                CreateCase(1, "Malaria", fromDate.AddDays(2), true),
                CreateCase(2, "Dengue", fromDate.AddDays(1), true),
                CreateCase(1, "Diabetes", fromDate.AddDays(1), false),
                CreateCase(1, "Old Dengue", fromDate.AddDays(-1), true)
            );

            await db.SaveChangesAsync();
        }

        var result = await repository.GetFacilityStatsAsync(fromDate);

        var facility1 = result.First(x => x.Id == 1);
        var facility2 = result.First(x => x.Id == 2);

        Assert.Equal(2, facility1.TotalCases);
        Assert.Equal(1, facility2.TotalCases);
    }

    private static CaseRecord CreateCase(
        int facilityId,
        string diseaseName,
        DateTime onsetDate,
        bool isCommunicable)
    {
        return new CaseRecord
        {
            PatientName = "Facility Test Patient",
            Phone = "9123456789",
            DiseaseId = 1,
            DiseaseName = diseaseName,
            DateOfBirth = DateTime.UtcNow.AddYears(-30),
            AddressOfPatient = "Test Address",
            OnsetDate = onsetDate,
            DateReported = onsetDate,
            CreatedDate = DateTime.UtcNow,
            IsCommunicable = isCommunicable,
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
    }
}