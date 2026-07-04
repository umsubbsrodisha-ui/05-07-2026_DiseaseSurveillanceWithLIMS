using Surveillance.Domain.Entities;
using Surveillance.Infrastructure.Repositories;

namespace Surveillance.Infrastructure.Tests;

public class RepositoryMasterDataTests
{
    [Fact]
    public async Task GetAllSymptomsAsync_Should_Return_Symptoms_Ordered_By_Name()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        using (var db = factory.CreateDbContext())
        {
            db.Symptoms.AddRange(
                new Symptom { Id = 1002, Name = "ZZZ Test Vomiting" },
                new Symptom { Id = 1003, Name = "AAA Test Fever" }
            );

            await db.SaveChangesAsync();
        }

        var result = await repository.GetAllSymptomsAsync();

        Assert.Contains(result, x => x.Name == "AAA Test Fever");
        Assert.Contains(result, x => x.Name == "ZZZ Test Vomiting");

        var expectedOrder = result.OrderBy(x => x.Name).Select(x => x.Name).ToList();
        var actualOrder = result.Select(x => x.Name).ToList();

        Assert.Equal(expectedOrder, actualOrder);
    }

    [Fact]
    public async Task GetAllSampleTypesAsync_Should_Return_SampleTypes_Ordered_By_Name()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        using (var db = factory.CreateDbContext())
        {
            db.SampleTypes.AddRange(
                new SampleType { Id = 1009, Name = "ZZZ Test Urine" },
                new SampleType { Id = 1010, Name = "AAA Test Blood" }
            );

            await db.SaveChangesAsync();
        }

        var result = await repository.GetAllSampleTypesAsync();

        Assert.Contains(result, x => x.Name == "AAA Test Blood");
        Assert.Contains(result, x => x.Name == "ZZZ Test Urine");

        var expectedOrder = result.OrderBy(x => x.Name).Select(x => x.Name).ToList();
        var actualOrder = result.Select(x => x.Name).ToList();

        Assert.Equal(expectedOrder, actualOrder);
    }

    [Fact]
    public async Task GetAllLabTestsAsync_Should_Return_LabTests_Ordered_By_Name()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        using (var db = factory.CreateDbContext())
        {
            db.LabTests.AddRange(
                new LabTest { Id = 1001, Name = "ZZZ Test Widal" },
                new LabTest { Id = 1002, Name = "AAA Test CBC" }
            );

            await db.SaveChangesAsync();
        }

        var result = await repository.GetAllLabTestsAsync();

        Assert.Contains(result, x => x.Name == "AAA Test CBC");
        Assert.Contains(result, x => x.Name == "ZZZ Test Widal");

        var expectedOrder = result.OrderBy(x => x.Name).Select(x => x.Name).ToList();
        var actualOrder = result.Select(x => x.Name).ToList();

        Assert.Equal(expectedOrder, actualOrder);
    }

    [Fact]
    public async Task GetAllDiseasesAsync_Should_Return_Diseases_Ordered_By_Name()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        using (var db = factory.CreateDbContext())
        {
            db.Diseases.AddRange(
                new Disease { Id = 1001, Name = "ZZZ Test Malaria", IsNotifiable = true },
                new Disease { Id = 1002, Name = "AAA Test Dengue", IsNotifiable = true }
            );

            await db.SaveChangesAsync();
        }

        var result = await repository.GetAllDiseasesAsync();

        Assert.Contains(result, x => x.Name == "AAA Test Dengue");
        Assert.Contains(result, x => x.Name == "ZZZ Test Malaria");

        var expectedOrder = result.OrderBy(x => x.Name).Select(x => x.Name).ToList();
        var actualOrder = result.Select(x => x.Name).ToList();

        Assert.Equal(expectedOrder, actualOrder);
    }

    [Fact]
    public async Task GetDiseaseByIdAsync_Should_Return_Disease_When_Found()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        using (var db = factory.CreateDbContext())
        {
            db.Diseases.Add(new Disease
            {
                Id = 1999,
                Name = "Test Disease By Id",
                IsNotifiable = true
            });

            await db.SaveChangesAsync();
        }

        var result = await repository.GetDiseaseByIdAsync(1999);

        Assert.NotNull(result);
        Assert.Equal("Test Disease By Id", result!.Name);
    }

    [Fact]
    public async Task GetDiseaseByIdAsync_Should_Return_Null_When_Not_Found()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var result = await repository.GetDiseaseByIdAsync(999999);

        Assert.Null(result);
    }
}