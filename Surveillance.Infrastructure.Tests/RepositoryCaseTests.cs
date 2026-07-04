using Microsoft.EntityFrameworkCore;
using Surveillance.Domain.Entities;
using Surveillance.Domain.Enums;
using Surveillance.Infrastructure.Repositories;

namespace Surveillance.Infrastructure.Tests;

public class RepositoryCaseTests
{
    private static CaseRecord CreateCaseRecord()
    {
        return new CaseRecord
        {
            PatientName = "John Doe",
            Phone = "9123456789",
            DiseaseId = 1,
            DiseaseName = "Dengue",
            DateOfBirth = DateTime.UtcNow.AddYears(-30),
            AddressOfPatient = "Unit 4, Ward 10",
            OnsetDate = DateTime.UtcNow.Date,
            DateReported = DateTime.UtcNow.Date,
            CreatedDate = DateTime.UtcNow,
            IsCommunicable = true,
            Status = CaseStatus.Suspected,
            FacilityId = 1,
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
    public async Task AddCaseAsync_Should_Save_CaseRecord()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var caseRecord = CreateCaseRecord();

        var result = await repository.AddCaseAsync(
            caseRecord,
            new List<int> { 1 },
            new List<int> { 1 },
            new List<int> { 1 });

        using var db = factory.CreateDbContext();

        Assert.True(result.Id > 0);
        Assert.Equal(1, await db.CaseRecords.CountAsync());
    }

    [Fact]
    public async Task AddCaseAsync_Should_Save_Distinct_CaseSymptoms()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        await repository.AddCaseAsync(
            CreateCaseRecord(),
            new List<int> { 1, 1, 2 },
            new List<int> { 1 },
            new List<int> { 1 });

        using var db = factory.CreateDbContext();

        Assert.Equal(2, await db.CaseRecordSymptoms.CountAsync());
    }

    [Fact]
    public async Task AddCaseAsync_Should_Create_Distinct_Samples_With_PendingCollection_Status()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        await repository.AddCaseAsync(
            CreateCaseRecord(),
            new List<int> { 1 },
            new List<int> { 1, 1, 2 },
            new List<int> { 1 });

        using var db = factory.CreateDbContext();

        var samples = await db.Samples.ToListAsync();

        Assert.Equal(2, samples.Count);
        Assert.All(samples, s =>
            Assert.Equal(SampleStatus.PendingCollection, s.Status));
        Assert.All(samples, s =>
            Assert.StartsWith("TMP-", s.Barcode));
    }

    [Fact]
    public async Task AddCaseAsync_Should_Create_LabTests_For_Each_Sample_And_Each_LabTest()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        await repository.AddCaseAsync(
            CreateCaseRecord(),
            new List<int> { 1 },
            new List<int> { 1, 2 },
            new List<int> { 1, 2, 3 });

        using var db = factory.CreateDbContext();

        Assert.Equal(2, await db.Samples.CountAsync());

        // 2 samples x 3 lab tests = 6 CaseRecordLabTests
        Assert.Equal(6, await db.CaseRecordLabTests.CountAsync());
    }

    [Fact]
    public async Task GetCaseByIdAsync_Should_Return_Null_When_Case_Not_Found()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var result = await repository.GetCaseByIdAsync(999);

        Assert.Null(result);
    }


    [Fact]
    public async Task GetCaseByIdAsync_Should_Return_Full_Case_Details()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var saved = await repository.AddCaseAsync(
            CreateCaseRecord(),
            new List<int> { 1 },
            new List<int> { 1 },
            new List<int> { 1 });

        using var db = factory.CreateDbContext();

        db.Users.Add(new ApplicationUser
        {
            Id = "test-user",
            UserName = "testuser"
        });

        await db.SaveChangesAsync();

        var result = await repository.GetCaseByIdAsync(saved.Id);

        Assert.NotNull(result);
        Assert.Equal(saved.Id, result!.Id);
        Assert.Equal("John Doe", result.PatientName);
        Assert.Equal("Dengue", result.DiseaseName);
        Assert.Equal("UCHC Unit-4", result.FacilityName);
        Assert.Contains("Fever", result.Symptoms);
        Assert.Single(result.Samples);
        Assert.Single(result.LabTests);
    }


    [Fact]
    public async Task GetCasesByFacilityAsync_Should_Return_Only_Selected_Facility_Cases()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var case1 = CreateCaseRecord();
        case1.FacilityId = 1;
        case1.PatientName = "Facility One Patient";

        var case2 = CreateCaseRecord();
        case2.FacilityId = 2;
        case2.PatientName = "Facility Two Patient";

        using (var db = factory.CreateDbContext())
        {
            db.CaseRecords.AddRange(case1, case2);
            await db.SaveChangesAsync();
        }

        var result = await repository.GetCasesByFacilityAsync(1);

        Assert.Single(result);
        Assert.Equal("Facility One Patient", result[0].PatientName);
    }


    [Fact]
    public async Task GetCasesByFacilityAsync_Should_Return_All_Facilities_When_FacilityId_Is_Zero()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var case1 = CreateCaseRecord();
        case1.FacilityId = 1;

        var case2 = CreateCaseRecord();
        case2.FacilityId = 2;

        using (var db = factory.CreateDbContext())
        {
            db.CaseRecords.AddRange(case1, case2);
            await db.SaveChangesAsync();
        }

        var result = await repository.GetCasesByFacilityAsync(0);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetCasesCountByFacilityAsync_Should_Count_Selected_Facility()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var case1 = CreateCaseRecord();
        case1.FacilityId = 1;

        var case2 = CreateCaseRecord();
        case2.FacilityId = 1;

        var case3 = CreateCaseRecord();
        case3.FacilityId = 2;

        using (var db = factory.CreateDbContext())
        {
            db.CaseRecords.AddRange(case1, case2, case3);
            await db.SaveChangesAsync();
        }

        var count = await repository.GetCasesCountByFacilityAsync(1);

        Assert.Equal(2, count);
    }












}