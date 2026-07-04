using Microsoft.EntityFrameworkCore;
using Surveillance.Domain.Entities;
using Surveillance.Domain.Enums;
using Surveillance.Infrastructure.Repositories;

namespace Surveillance.Infrastructure.Tests;

public class RepositoryLabTests
{
    [Fact]
    public async Task UpdateSampleStatusAsync_Should_Return_False_When_Sample_Not_Found()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var result = await repository.UpdateSampleStatusAsync(
            Guid.NewGuid(),
            SampleStatus.Collected,
            "BAR001",
            "LT User",
            "Collected successfully",
            null);

        Assert.False(result);
    }

    [Fact]
    public async Task UpdateSampleStatusAsync_Should_Set_Collected_Status_And_Timestamp()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var sampleId = await CreateSampleAsync(factory, facilityId: 1);

        var result = await repository.UpdateSampleStatusAsync(
            sampleId,
            SampleStatus.Collected,
            "BAR001",
            "LT User",
            "Collected successfully",
            null);

        using var db = factory.CreateDbContext();
        var sample = await db.Samples.FindAsync(sampleId);

        Assert.True(result);
        Assert.NotNull(sample);
        Assert.Equal(SampleStatus.Collected, sample!.Status);
        Assert.Equal("BAR001", sample.Barcode);
        Assert.Equal("LT User", sample.CollectedBy);
        Assert.Equal("Collected successfully", sample.CollectionNotes);
        Assert.NotNull(sample.CollectedAt);
    }

    [Fact]
    public async Task UpdateSampleStatusAsync_Should_Set_Dispatched_Status_Reference_And_Timestamp()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var sampleId = await CreateSampleAsync(factory, facilityId: 1);

        var result = await repository.UpdateSampleStatusAsync(
            sampleId,
            SampleStatus.Dispatched,
            null,
            null,
            null,
            "DISP-001");

        using var db = factory.CreateDbContext();
        var sample = await db.Samples.FindAsync(sampleId);

        Assert.True(result);
        Assert.NotNull(sample);
        Assert.Equal(SampleStatus.Dispatched, sample!.Status);
        Assert.Equal("DISP-001", sample.DispatchReferenceNo);
        Assert.NotNull(sample.DispatchedAt);
    }

    [Fact]
    public async Task UpdateSampleStatusAsync_Should_Set_Received_Status_And_Timestamp()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var sampleId = await CreateSampleAsync(factory, facilityId: 1);

        var result = await repository.UpdateSampleStatusAsync(
            sampleId,
            SampleStatus.Received,
            null,
            null,
            null,
            null);

        using var db = factory.CreateDbContext();
        var sample = await db.Samples.FindAsync(sampleId);

        Assert.True(result);
        Assert.NotNull(sample);
        Assert.Equal(SampleStatus.Received, sample!.Status);
        Assert.NotNull(sample.ReceivedAtLabAt);
    }

    [Fact]
    public async Task GetSampleQueueByFacilityAsync_Should_Filter_By_Facility()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        await CreateSampleAsync(factory, facilityId: 1, patientName: "Facility One Patient");
        await CreateSampleAsync(factory, facilityId: 2, patientName: "Facility Two Patient");

        var result = await repository.GetSampleQueueByFacilityAsync(1);

        Assert.Single(result);
        Assert.Equal(1, result[0].FacilityId);
        Assert.Equal("Facility One Patient", result[0].PatientName);
    }

    [Fact]
    public async Task GetSampleQueueByFacilityAsync_Should_Return_All_When_FacilityId_Is_Zero()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        await CreateSampleAsync(factory, facilityId: 1);
        await CreateSampleAsync(factory, facilityId: 2);

        var result = await repository.GetSampleQueueByFacilityAsync(0);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetLabWorkbenchByFacilityAsync_Should_Return_Only_Received_Processing_Or_Tested_Samples()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        await CreateLabTestRecordAsync(factory, facilityId: 1, SampleStatus.Received, "REC-001");
        await CreateLabTestRecordAsync(factory, facilityId: 1, SampleStatus.Processing, "PRO-001");
        await CreateLabTestRecordAsync(factory, facilityId: 1, SampleStatus.Tested, "TES-001");
        await CreateLabTestRecordAsync(factory, facilityId: 1, SampleStatus.PendingCollection, "PEN-001");

        var result = await repository.GetLabWorkbenchByFacilityAsync(0);

        Assert.Equal(3, result.Count);
        Assert.DoesNotContain(result, x => x.SampleBarcode == "PEN-001");
        Assert.Contains(result, x => x.SampleBarcode == "REC-001");
        Assert.Contains(result, x => x.SampleBarcode == "PRO-001");
        Assert.Contains(result, x => x.SampleBarcode == "TES-001");
    }

    [Fact]
    public async Task GetLabWorkbenchByFacilityAsync_Should_Filter_By_Facility()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        await CreateLabTestRecordAsync(factory, facilityId: 1, SampleStatus.Received, "FAC1");
        await CreateLabTestRecordAsync(factory, facilityId: 2, SampleStatus.Received, "FAC2");

        var result = await repository.GetLabWorkbenchByFacilityAsync(1);

        Assert.Single(result);
        Assert.Equal(1, result[0].FacilityId);
        Assert.Equal("FAC1", result[0].SampleBarcode);
    }

    private static async Task<Guid> CreateSampleAsync(
        TestDbContextFactory factory,
        int facilityId,
        string patientName = "John Doe")
    {
        using var db = factory.CreateDbContext();

        var caseRecord = CreateCaseRecord(facilityId, patientName);

        db.CaseRecords.Add(caseRecord);
        await db.SaveChangesAsync();

        var sample = new Sample
        {
            CaseRecordId = caseRecord.Id,
            SampleTypeId = 1,
            Status = SampleStatus.PendingCollection,
            Barcode = $"TMP-{Guid.NewGuid():N}",
            CreatedAt = DateTime.UtcNow,
            CollectionNotes = "Awaiting sample collection"
        };

        db.Samples.Add(sample);
        await db.SaveChangesAsync();

        return sample.Id;
    }

    private static async Task<Guid> CreateLabTestRecordAsync(
        TestDbContextFactory factory,
        int facilityId,
        SampleStatus sampleStatus,
        string barcode)
    {
        using var db = factory.CreateDbContext();

        var caseRecord = CreateCaseRecord(facilityId, $"Patient {barcode}");

        db.CaseRecords.Add(caseRecord);
        await db.SaveChangesAsync();

        var sample = new Sample
        {
            CaseRecordId = caseRecord.Id,
            SampleTypeId = 1,
            Status = sampleStatus,
            Barcode = barcode,
            CreatedAt = DateTime.UtcNow,
            ReceivedAtLabAt = sampleStatus == SampleStatus.Received ||
                              sampleStatus == SampleStatus.Processing ||
                              sampleStatus == SampleStatus.Tested
                ? DateTime.UtcNow
                : null,
            CollectionNotes = "Test sample"
        };

        db.Samples.Add(sample);
        await db.SaveChangesAsync();

        var labTest = new CaseRecordLabTest
        {
            Id = Guid.NewGuid(),
            CaseRecordId = caseRecord.Id,
            SampleId = sample.Id,
            LabTestId = 1,
            TestedAt = sampleStatus == SampleStatus.Tested
                ? DateTime.UtcNow
                : null
        };

        db.CaseRecordLabTests.Add(labTest);
        await db.SaveChangesAsync();

        return labTest.Id;
    }

    private static CaseRecord CreateCaseRecord(
        int facilityId,
        string patientName)
    {
        return new CaseRecord
        {
            PatientName = patientName,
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
    public async Task EnterLabResultAsync_Should_Return_Null_When_LabTest_Not_Found()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var result = await repository.EnterLabResultAsync(
            Guid.NewGuid(),
            "Positive",
            LabResultStatus.Positive,
            "mb-user",
            true,
            "mo-user",
            "Confirmed",
            null);

        Assert.Null(result);
    }


    [Fact]
    public async Task EnterLabResultAsync_Should_Save_Positive_Verified_Result_And_Confirm_Case()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var labTestId = await CreateLabTestRecordAsync(
            factory,
            facilityId: 1,
            SampleStatus.Received,
            "BAR-POS");

        var resultId = await repository.EnterLabResultAsync(
            labTestId,
            "Positive",
            LabResultStatus.Positive,
            "mb-user",
            true,
            "mo-user",
            "Confirmed positive",
            "/reports/positive.pdf");

        using var db = factory.CreateDbContext();

        var labResult = await db.LabResults.FindAsync(resultId);
        var labTest = await db.CaseRecordLabTests
            .Include(x => x.Sample)
            .Include(x => x.CaseRecord)
            .FirstAsync(x => x.Id == labTestId);

        Assert.NotNull(resultId);
        Assert.NotNull(labResult);
        Assert.Equal(LabResultStatus.Positive, labResult!.ResultStatus);
        Assert.Equal("/lab-report/" + labResult.Id, labResult.ReportLink);

        Assert.Equal(SampleStatus.Tested, labTest.Sample.Status);
        Assert.Equal(CaseStatus.Confirmed, labTest.CaseRecord.Status);
        Assert.NotNull(labTest.CaseRecord.LabConfirmedDate);
        Assert.Equal("/reports/positive.pdf", labTest.ReportPath);
    }

    [Fact]
    public async Task EnterLabResultAsync_Should_Save_Negative_Verified_Result_And_Mark_Case_Negative()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var labTestId = await CreateLabTestRecordAsync(
            factory,
            facilityId: 1,
            SampleStatus.Received,
            "BAR-NEG");

        await repository.EnterLabResultAsync(
            labTestId,
            "Negative",
            LabResultStatus.Negative,
            "mb-user",
            true,
            "mo-user",
            "Confirmed negative",
            null);

        using var db = factory.CreateDbContext();

        var labTest = await db.CaseRecordLabTests
            .Include(x => x.Sample)
            .Include(x => x.CaseRecord)
            .FirstAsync(x => x.Id == labTestId);

        Assert.Equal(SampleStatus.Tested, labTest.Sample.Status);
        Assert.Equal(CaseStatus.Negative, labTest.CaseRecord.Status);
        Assert.NotNull(labTest.CaseRecord.LabConfirmedDate);
    }

    [Fact]
    public async Task EnterLabResultAsync_Should_Not_Change_Case_Status_When_Result_Is_Not_Verified()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var labTestId = await CreateLabTestRecordAsync(
            factory,
            facilityId: 1,
            SampleStatus.Received,
            "BAR-UNVERIFIED");

        await repository.EnterLabResultAsync(
            labTestId,
            "Positive",
            LabResultStatus.Positive,
            "mb-user",
            false,
            null,
            "Not verified yet",
            null);

        using var db = factory.CreateDbContext();

        var labTest = await db.CaseRecordLabTests
            .Include(x => x.CaseRecord)
            .FirstAsync(x => x.Id == labTestId);

        Assert.Equal(CaseStatus.Suspected, labTest.CaseRecord.Status);
        Assert.Null(labTest.CaseRecord.LabConfirmedDate);
    }

    [Fact]
    public async Task GetLabReportByIdAsync_Should_Return_Null_When_Result_Not_Found()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var result = await repository.GetLabReportByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetLabReportByIdAsync_Should_Return_Report_Details()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var labTestId = await CreateLabTestRecordAsync(
            factory,
            facilityId: 1,
            SampleStatus.Received,
            "BAR-REPORT");

        var labResultId = await repository.EnterLabResultAsync(
            labTestId,
            "Positive",
            LabResultStatus.Positive,
            "mb-user",
            true,
            "mo-user",
            "Confirmed positive",
            null);

        var result = await repository.GetLabReportByIdAsync(labResultId!.Value);

        Assert.NotNull(result);
        Assert.Equal(labResultId.Value, result!.LabResultId);
        Assert.Equal("Dengue", result.DiseaseName);
        Assert.Equal("BAR-REPORT", result.SampleBarcode);
        Assert.Equal(LabResultStatus.Positive, result.ResultStatus);
        Assert.Equal("Positive", result.ResultValue);
        Assert.Equal("Confirmed positive", result.Remarks);
    }


    [Fact]
    public async Task GetCaseLabReportByCaseIdAsync_Should_Return_Report_For_Case()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var labTestId = await CreateLabTestRecordAsync(
            factory,
            facilityId: 1,
            SampleStatus.Received,
            "BAR-CASE-REPORT");

        await repository.EnterLabResultAsync(
            labTestId,
            "Positive",
            LabResultStatus.Positive,
            "mb-user",
            true,
            "mo-user",
            "Case report positive",
            null);

        using var db = factory.CreateDbContext();

        var caseRecordId = await db.CaseRecordLabTests
            .Where(x => x.Id == labTestId)
            .Select(x => x.CaseRecordId)
            .FirstAsync();

        var result = await repository.GetCaseLabReportByCaseIdAsync(caseRecordId);

        Assert.NotNull(result);
        Assert.Equal(caseRecordId, result!.CaseRecordId);
        Assert.Equal("Dengue", result.DiseaseName);
        Assert.Equal("BAR-CASE-REPORT", result.Barcode);
        Assert.Single(result.Tests);
        Assert.Equal("Positive", result.Tests[0].ResultStatus);
    }



    [Fact]
    public async Task GetCaseLabReportByCaseIdAsync_Should_Return_Null_When_Case_Not_Found()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var result = await repository.GetCaseLabReportByCaseIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task AreAllLabTestsVerifiedForCaseAsync_Should_Return_False_When_No_LabTests()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var result = await repository.AreAllLabTestsVerifiedForCaseAsync(999);

        Assert.False(result);
    }


    [Fact]
    public async Task AreAllLabTestsVerifiedForCaseAsync_Should_Return_True_When_All_LabTests_Have_Verified_Result()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var labTestId = await CreateLabTestRecordAsync(factory, 1, SampleStatus.Received, "BAR-VERIFIED");

        await repository.EnterLabResultAsync(
            labTestId,
            "Positive",
            LabResultStatus.Positive,
            "mb-user",
            true,
            "mo-user",
            "Verified",
            null);

        using var db = factory.CreateDbContext();

        var caseRecordId = await db.CaseRecordLabTests
            .Where(x => x.Id == labTestId)
            .Select(x => x.CaseRecordId)
            .FirstAsync();

        var result = await repository.AreAllLabTestsVerifiedForCaseAsync(caseRecordId);

        Assert.True(result);
    }




    [Fact]
    public async Task HasAnyPositiveLabResultForCaseAsync_Should_Return_True_When_Verified_Positive_Result_Exists()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var labTestId = await CreateLabTestRecordAsync(factory, 1, SampleStatus.Received, "BAR-POSITIVE");

        await repository.EnterLabResultAsync(
            labTestId,
            "Positive",
            LabResultStatus.Positive,
            "mb-user",
            true,
            "mo-user",
            "Positive",
            null);

        using var db = factory.CreateDbContext();

        var caseRecordId = await db.CaseRecordLabTests
            .Where(x => x.Id == labTestId)
            .Select(x => x.CaseRecordId)
            .FirstAsync();

        var result = await repository.HasAnyPositiveLabResultForCaseAsync(caseRecordId);

        Assert.True(result);
    }


    [Fact]
    public async Task HasAnyPositiveLabResultForCaseAsync_Should_Return_False_When_Positive_Result_Is_Not_Verified()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var labTestId = await CreateLabTestRecordAsync(factory, 1, SampleStatus.Received, "BAR-UNVERIFIED-POSITIVE");

        await repository.EnterLabResultAsync(
            labTestId,
            "Positive",
            LabResultStatus.Positive,
            "mb-user",
            false,
            null,
            "Unverified",
            null);

        using var db = factory.CreateDbContext();

        var caseRecordId = await db.CaseRecordLabTests
            .Where(x => x.Id == labTestId)
            .Select(x => x.CaseRecordId)
            .FirstAsync();

        var result = await repository.HasAnyPositiveLabResultForCaseAsync(caseRecordId);

        Assert.False(result);
    }



    [Fact]
    public async Task GetSampleNotificationDetailsAsync_Should_Return_Details_For_Sample()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var sampleId = await CreateSampleAsync(factory, facilityId: 1);

        var result = await repository.GetSampleNotificationDetailsAsync(sampleId);

        Assert.NotNull(result);
        Assert.Equal(sampleId, result!.SampleId);
        Assert.Equal(1, result.FacilityId);
    }


    [Fact]
    public async Task GetLabResultNotificationDetailsAsync_Should_Return_Details_For_LabTest()
    {
        var factory = new TestDbContextFactory();
        var repository = new Repository(factory);

        var labTestId = await CreateLabTestRecordAsync(factory, 1, SampleStatus.Received, "BAR-LAB-NOTIFY");

        var result = await repository.GetLabResultNotificationDetailsAsync(labTestId);

        Assert.NotNull(result);
        Assert.Equal(labTestId, result!.CaseRecordLabTestId);
        Assert.Equal(1, result.FacilityId);
    }



}