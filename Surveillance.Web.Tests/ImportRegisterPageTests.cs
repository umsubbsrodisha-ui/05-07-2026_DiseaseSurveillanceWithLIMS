using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Surveillance.Application.DTOs.RegisterImport;
using Surveillance.Application.Interfaces.Services;
using UPHC.SurveillanceDashboard.Components.Pages.RegisterImport;

namespace Surveillance.Web.Tests;

public class ImportRegisterPageTests : BunitContext
{
    [Fact]
    public void ImportRegister_Should_Render_Title_And_Upload_Section()
    {
        var ocrService = new Mock<IRegisterOcrService>();
        var excelService = new Mock<IRegisterExcelExportService>();

        Services.AddSingleton(ocrService.Object);
        Services.AddSingleton(excelService.Object);

        var component = Render<ImportRegister>();

        Assert.Contains(
      "Import Hospital Register From Photo",
      component.Markup);
    }



    [Fact]
    public void ImportRegister_Should_Show_Upload_Input_And_No_Result_Section_Initially()
    {
        var ocrService = new Mock<IRegisterOcrService>();
        var excelService = new Mock<IRegisterExcelExportService>();

        Services.AddSingleton(ocrService.Object);
        Services.AddSingleton(excelService.Object);

        var component = Render<ImportRegister>();

        Assert.Contains("Upload register image / OCR text / CSV", component.Markup);

        var fileInput = component.Find("input[type=file]");
        Assert.NotNull(fileInput);
        Assert.Equal(".jpg,.jpeg,.png,.bmp,.tif,.tiff,.txt,.csv", fileInput.GetAttribute("accept"));

        Assert.DoesNotContain("Export Excel", component.Markup);
        Assert.DoesNotContain("Rows Detected", component.Markup);
    }



    [Fact]
    public void ImportRegister_Should_Show_Local_Ocr_Office_Test_Help_Text()
    {
        var ocrService = new Mock<IRegisterOcrService>();
        var excelService = new Mock<IRegisterExcelExportService>();

        Services.AddSingleton(ocrService.Object);
        Services.AddSingleton(excelService.Object);

        var component = Render<ImportRegister>();

        Assert.Contains("Local OCR", component.Markup);
        Assert.Contains("NIC friendly", component.Markup);
        Assert.Contains("Tesseract is not installed yet", component.Markup);
        Assert.Contains("TXT/CSV sample", component.Markup);
    }


    [Fact]
    public void ImportRegister_Should_Not_Show_Processing_Error_Or_Warnings_Initially()
    {
        var ocrService = new Mock<IRegisterOcrService>();
        var excelService = new Mock<IRegisterExcelExportService>();

        Services.AddSingleton(ocrService.Object);
        Services.AddSingleton(excelService.Object);

        var component = Render<ImportRegister>();

        Assert.DoesNotContain("Processing register locally", component.Markup);
        Assert.DoesNotContain("alert-danger", component.Markup);
        Assert.DoesNotContain("alert-warning", component.Markup);
        Assert.DoesNotContain("Raw OCR Text", component.Markup);
        Assert.DoesNotContain("Verify OCR Rows Before Export", component.Markup);
    }


    [Fact]
    public void ImportRegister_Should_Render_Single_File_Input()
    {
        var ocrService = new Mock<IRegisterOcrService>();
        var excelService = new Mock<IRegisterExcelExportService>();

        Services.AddSingleton(ocrService.Object);
        Services.AddSingleton(excelService.Object);

        var component = Render<ImportRegister>();

        var inputs = component.FindAll("input[type=file]");

        Assert.Single(inputs);
    }


    [Fact]
    public void ImportRegister_Should_Render_Upload_Card()
    {
        var ocrService = new Mock<IRegisterOcrService>();
        var excelService = new Mock<IRegisterExcelExportService>();

        Services.AddSingleton(ocrService.Object);
        Services.AddSingleton(excelService.Object);

        var component = Render<ImportRegister>();

        var card = component.Find(".upload-card");

        Assert.NotNull(card);
    }


    [Fact]
    public void ImportRegister_Should_Render_Hero_Section()
    {
        var ocrService = new Mock<IRegisterOcrService>();
        var excelService = new Mock<IRegisterExcelExportService>();

        Services.AddSingleton(ocrService.Object);
        Services.AddSingleton(excelService.Object);

        var component = Render<ImportRegister>();

        var hero = component.Find(".register-hero");

        Assert.NotNull(hero);

        Assert.Contains("Local OCR", hero.TextContent);
        Assert.Contains("Import Hospital Register", hero.TextContent);
    }


    [Fact]
    public void ImportRegister_Should_Render_Ocr_Result_Table_When_Result_Is_Set()
    {
        var ocrService = new Mock<IRegisterOcrService>();
        var excelService = new Mock<IRegisterExcelExportService>();

        Services.AddSingleton(ocrService.Object);
        Services.AddSingleton(excelService.Object);

        var component = Render<ImportRegister>();

        var result = new RegisterOcrResultDto
        {
            SourceFileName = "register.csv",
            OcrText = "John Doe,30,M,9123456789,Dengue,Unit 4",
            Rows =
        {
            new RegisterImportRowDto
            {
                RowNumber = 1,
                PatientName = "John Doe",
                Age = "30",
                Gender = "M",
                Phone = "9123456789",
                DiseaseName = "Dengue",
                Address = "Unit 4",
                Confidence = 0.85m,
                IsSelected = true,
                RawText = "John Doe 30 M 9123456789 Dengue Unit 4"
            }
        }
        };

        component.Instance.GetType()
            .GetField("ocrResult", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .SetValue(component.Instance, result);

        component.Render();

        Assert.Contains("Rows Detected", component.Markup);
        Assert.Contains("Rows Selected", component.Markup);
        Assert.Contains("Verify OCR Rows Before Export", component.Markup);
        Assert.Contains("John Doe", component.Markup);
        Assert.Contains("Dengue", component.Markup);
        Assert.Contains("Raw OCR Text", component.Markup);
    }

    [Fact]
    public void ImportRegister_Should_Render_Warnings_When_Ocr_Result_Has_Warnings()
    {
        var ocrService = new Mock<IRegisterOcrService>();
        var excelService = new Mock<IRegisterExcelExportService>();

        Services.AddSingleton(ocrService.Object);
        Services.AddSingleton(excelService.Object);

        var component = Render<ImportRegister>();

        var result = new RegisterOcrResultDto
        {
            SourceFileName = "register.csv",
            OcrText = "",
            Warnings =
        {
            "Low confidence OCR result",
            "No structured rows detected"
        }
        };

        component.Instance.GetType()
            .GetField("ocrResult", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .SetValue(component.Instance, result);

        component.Render();

        Assert.Contains("alert-warning", component.Markup);
        Assert.Contains("Low confidence OCR result", component.Markup);
        Assert.Contains("No structured rows detected", component.Markup);
    }















}