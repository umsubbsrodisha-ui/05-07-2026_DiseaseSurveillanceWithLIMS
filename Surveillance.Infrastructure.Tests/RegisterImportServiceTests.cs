using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Surveillance.Application.DTOs.RegisterImport;
using Surveillance.Infrastructure.Services.Ocr;
using System.IO.Compression;
using System.Text;

namespace Surveillance.Infrastructure.Tests;

public class RegisterImportServiceTests
{
    [Fact]
    public void ExportToExcel_Should_Create_Valid_Xlsx_Zip()
    {
        var service = new RegisterExcelExportService();

        var rows = new List<RegisterImportRowDto>
        {
            new()
            {
                RowNumber = 1,
                PatientName = "John Doe",
                Age = "30",
                Gender = "M",
                Phone = "9123456789",
                DiseaseName = "Dengue",
                Address = "Unit 4",
                Confidence = 0.75m,
                IsSelected = true,
                RawText = "John Doe 30 M 9123456789 Dengue Unit 4"
            }
        };

        var bytes = service.ExportToExcel(rows);

        Assert.NotEmpty(bytes);

        using var memory = new MemoryStream(bytes);
        using var zip = new ZipArchive(memory, ZipArchiveMode.Read);

        Assert.NotNull(zip.GetEntry("[Content_Types].xml"));
        Assert.NotNull(zip.GetEntry("xl/workbook.xml"));
        Assert.NotNull(zip.GetEntry("xl/worksheets/sheet1.xml"));
    }

    [Fact]
    public void ExportToExcel_Should_Include_Selected_Rows_Only()
    {
        var service = new RegisterExcelExportService();

        var rows = new List<RegisterImportRowDto>
        {
            new()
            {
                RowNumber = 1,
                PatientName = "Selected Patient",
                DiseaseName = "Dengue",
                IsSelected = true
            },
            new()
            {
                RowNumber = 2,
                PatientName = "Ignored Patient",
                DiseaseName = "Malaria",
                IsSelected = false
            }
        };

        var bytes = service.ExportToExcel(rows);

        using var memory = new MemoryStream(bytes);
        using var zip = new ZipArchive(memory, ZipArchiveMode.Read);

        var sheet = zip.GetEntry("xl/worksheets/sheet1.xml");
        Assert.NotNull(sheet);

        using var reader = new StreamReader(sheet!.Open());
        var xml = reader.ReadToEnd();

        Assert.Contains("Selected Patient", xml);
        Assert.Contains("Dengue", xml);
        Assert.DoesNotContain("Ignored Patient", xml);
        Assert.DoesNotContain("Malaria", xml);
    }

    [Fact]
    public void ExportToExcel_Should_Escape_Xml_Special_Characters()
    {
        var service = new RegisterExcelExportService();

        var rows = new List<RegisterImportRowDto>
        {
            new()
            {
                RowNumber = 1,
                PatientName = "John & Sons <Test>",
                DiseaseName = "Dengue",
                IsSelected = true
            }
        };

        var bytes = service.ExportToExcel(rows);

        using var memory = new MemoryStream(bytes);
        using var zip = new ZipArchive(memory, ZipArchiveMode.Read);

        var sheet = zip.GetEntry("xl/worksheets/sheet1.xml");
        Assert.NotNull(sheet);

        using var reader = new StreamReader(sheet!.Open());
        var xml = reader.ReadToEnd();

        Assert.Contains("John &amp; Sons &lt;Test&gt;", xml);
    }

    [Fact]
    public async Task ExtractRegisterRowsAsync_Should_Parse_Csv_Text_File()
    {
        var service = CreateOcrService();

        var text = """
Patient Name,Age,Gender,Phone,Disease,Address
John Doe,30,M,9123456789,Dengue,Unit 4 Ward 10
Jane Doe,25,F,9876543210,Malaria,Unit 8 Ward 12
""";

        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes(text));

        var result = await service.ExtractRegisterRowsAsync(stream, "register.csv");

        Assert.Equal("register.csv", result.SourceFileName);
        Assert.Equal(2, result.Rows.Count);

        Assert.Equal("John Doe", result.Rows[0].PatientName);
        Assert.Equal("30", result.Rows[0].Age);
        Assert.Equal("M", result.Rows[0].Gender);
        Assert.Equal("9123456789", result.Rows[0].Phone);
        Assert.Equal("Dengue", result.Rows[0].DiseaseName);
        Assert.Equal("Unit 4 Ward 10", result.Rows[0].Address);

        Assert.Empty(result.Warnings);
    }

    [Fact]
    public async Task ExtractRegisterRowsAsync_Should_Parse_Pipe_Separated_Text_File()
    {
        var service = CreateOcrService();

        var text = """
Patient Name | Age | Gender | Phone | Disease | Address
Rahul Das | 40 | M | 9123456789 | Cholera | Badagada Ward 44
""";

        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes(text));

        var result = await service.ExtractRegisterRowsAsync(stream, "register.txt");

        Assert.Single(result.Rows);
        Assert.Equal("Rahul Das", result.Rows[0].PatientName);
        Assert.Equal("Cholera", result.Rows[0].DiseaseName);
        Assert.Equal("9123456789", result.Rows[0].Phone);
    }

    [Fact]
    public async Task ExtractRegisterRowsAsync_Should_Return_Warning_When_No_Rows_Detected()
    {
        var service = CreateOcrService();

        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes("Hospital Register\nSl No\n"));

        var result = await service.ExtractRegisterRowsAsync(stream, "empty.txt");

        Assert.Empty(result.Rows);
        Assert.Contains(result.Warnings, x => x.Contains("No structured rows"));
    }

    private static LocalRegisterOcrService CreateOcrService()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["RegisterOcr:TesseractPath"] = "tesseract",
                ["RegisterOcr:Languages"] = "eng",
                ["RegisterOcr:PageSegmentationMode"] = "6"
            })
            .Build();

        return new LocalRegisterOcrService(
            configuration,
            new TestHostEnvironment());
    }

    private sealed class TestHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "Surveillance.Infrastructure.Tests";
        public string ContentRootPath { get; set; } = Path.GetTempPath();
        public IFileProvider ContentRootFileProvider { get; set; } = null!;
    }
}