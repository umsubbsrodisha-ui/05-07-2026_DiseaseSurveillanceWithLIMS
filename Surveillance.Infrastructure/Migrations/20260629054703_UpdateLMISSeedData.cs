using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UPHC.SurveillanceDashboard.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLMISSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "DiseaseLabTests",
                columns: new[] { "DiseaseId", "LabTestId" },
                values: new object[,]
                {
                    { 3, 6 },
                    { 3, 13 },
                    { 5, 6 },
                    { 5, 7 },
                    { 11, 9 },
                    { 11, 12 },
                    { 12, 12 },
                    { 12, 25 },
                    { 13, 21 },
                    { 14, 22 },
                    { 15, 23 },
                    { 16, 24 }
                });

            migrationBuilder.InsertData(
                table: "DiseaseSymptoms",
                columns: new[] { "DiseaseId", "SymptomId", "Weight" },
                values: new object[,]
                {
                    { 3, 1, 8 },
                    { 3, 2, 5 },
                    { 3, 3, 6 },
                    { 3, 9, 10 },
                    { 5, 1, 8 },
                    { 5, 6, 8 },
                    { 5, 8, 7 },
                    { 5, 20, 6 },
                    { 7, 1, 9 },
                    { 7, 2, 6 },
                    { 7, 5, 6 },
                    { 7, 12, 7 },
                    { 9, 21, 6 },
                    { 10, 1, 6 },
                    { 10, 3, 8 },
                    { 10, 18, 7 },
                    { 11, 1, 8 },
                    { 11, 2, 8 },
                    { 11, 13, 10 },
                    { 11, 14, 7 },
                    { 12, 1, 8 },
                    { 12, 13, 7 },
                    { 12, 14, 9 },
                    { 14, 11, 8 },
                    { 14, 12, 6 },
                    { 14, 22, 6 },
                    { 15, 1, 8 },
                    { 15, 11, 7 },
                    { 15, 21, 7 },
                    { 16, 1, 8 },
                    { 16, 3, 6 },
                    { 16, 18, 6 },
                    { 17, 1, 5 },
                    { 17, 14, 7 },
                    { 18, 1, 8 },
                    { 18, 16, 8 },
                    { 18, 22, 7 },
                    { 19, 1, 6 },
                    { 19, 18, 6 },
                    { 20, 15, 5 },
                    { 20, 19, 10 },
                    { 21, 1, 5 },
                    { 21, 16, 7 },
                    { 21, 18, 7 }
                });

            migrationBuilder.InsertData(
                table: "Diseases",
                columns: new[] { "Id", "IsNotifiable", "Name" },
                values: new object[,]
                {
                    { 22, true, "Ebola Virus Disease" },
                    { 23, true, "Marburg Virus Disease" },
                    { 24, true, "Zika Virus Disease" },
                    { 25, true, "Hepatitis A" },
                    { 26, true, "Hepatitis E" },
                    { 27, true, "Chickenpox" },
                    { 28, true, "Mumps" },
                    { 29, true, "Diphtheria" },
                    { 30, true, "Pertussis" },
                    { 31, true, "Polio" },
                    { 32, true, "Hand Foot and Mouth Disease" }
                });

            migrationBuilder.InsertData(
                table: "LabTests",
                columns: new[] { "Id", "CreatedAt", "Description", "ExpectedTurnaroundHours", "IsActive", "Name", "RequiresVerification", "ShortCode" },
                values: new object[,]
                {
                    { 26, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ebola virus real-time reverse transcription PCR", 48, true, "Ebola RT-PCR", true, "EBOVPCR" },
                    { 27, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ebola virus antigen rapid diagnostic test", 24, true, "Ebola Antigen Rapid Test", true, "EBOVRDT" },
                    { 28, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ebola virus IgM antibody ELISA", 48, true, "Ebola IgM ELISA", true, "EBOVIGM" },
                    { 29, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ebola virus IgG antibody ELISA", 48, true, "Ebola IgG ELISA", true, "EBOVIGG" },
                    { 30, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Marburg virus real-time reverse transcription PCR", 48, true, "Marburg RT-PCR", true, "MARVPCR" },
                    { 31, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Zika virus real-time reverse transcription PCR", 48, true, "Zika RT-PCR", true, "ZIKAPCR" },
                    { 32, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Zika virus IgM antibody ELISA", 48, true, "Zika IgM ELISA", true, "ZIKAIGM" },
                    { 33, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Hepatitis A IgM antibody test", 48, true, "Hepatitis A IgM", true, "HAVIGM" },
                    { 34, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Hepatitis E IgM antibody test", 48, true, "Hepatitis E IgM", true, "HEVIGM" },
                    { 35, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Varicella zoster virus IgM antibody test", 48, true, "Varicella IgM", true, "VZVIGM" },
                    { 36, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Mumps IgM antibody test", 48, true, "Mumps IgM", true, "MUMPSIGM" },
                    { 37, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Throat swab culture", 72, true, "Throat Swab Culture", true, "THRCULT" },
                    { 38, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bordetella pertussis PCR", 48, true, "Pertussis PCR", true, "PERTPCR" },
                    { 39, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Poliovirus RT-PCR from stool sample", 72, true, "Polio Stool RT-PCR", true, "POLPCR" },
                    { 40, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Enterovirus RT-PCR for hand, foot and mouth disease", 48, true, "HFMD RT-PCR", true, "HFMDRTPCR" }
                });

            migrationBuilder.InsertData(
                table: "SampleTypes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 10, "EDTA Whole Blood" },
                    { 11, "Oral Swab" },
                    { 12, "Nasopharyngeal Swab" },
                    { 13, "Throat Swab" }
                });

            migrationBuilder.InsertData(
                table: "Symptoms",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 26, null, "Muscle Pain" },
                    { 27, null, "Weakness" },
                    { 28, null, "Unexplained Bleeding" },
                    { 29, null, "Red Eyes" },
                    { 30, null, "Difficulty Swallowing" },
                    { 31, null, "Runny Nose" },
                    { 32, null, "Parotid Swelling" },
                    { 33, null, "Pseudomembrane In Throat" },
                    { 34, null, "Whooping Cough" },
                    { 35, null, "Mouth Ulcers" },
                    { 36, null, "Hand Foot Rash" }
                });

            migrationBuilder.InsertData(
                table: "DiseaseLabTests",
                columns: new[] { "DiseaseId", "LabTestId" },
                values: new object[,]
                {
                    { 22, 1 },
                    { 22, 14 },
                    { 22, 15 },
                    { 22, 26 },
                    { 22, 27 },
                    { 22, 28 },
                    { 22, 29 },
                    { 23, 1 },
                    { 23, 14 },
                    { 23, 15 },
                    { 23, 30 },
                    { 24, 31 },
                    { 24, 32 },
                    { 25, 14 },
                    { 25, 33 },
                    { 26, 14 },
                    { 26, 34 },
                    { 27, 35 },
                    { 28, 36 },
                    { 29, 37 },
                    { 30, 38 },
                    { 31, 39 },
                    { 32, 40 }
                });

            migrationBuilder.InsertData(
                table: "DiseaseSymptoms",
                columns: new[] { "DiseaseId", "SymptomId", "Weight" },
                values: new object[,]
                {
                    { 15, 26, 8 },
                    { 17, 30, 8 },
                    { 22, 1, 10 },
                    { 22, 2, 8 },
                    { 22, 4, 9 },
                    { 22, 5, 9 },
                    { 22, 12, 8 },
                    { 22, 20, 5 },
                    { 22, 22, 9 },
                    { 22, 23, 7 },
                    { 22, 26, 8 },
                    { 22, 27, 9 },
                    { 22, 28, 10 },
                    { 22, 29, 6 },
                    { 23, 1, 10 },
                    { 23, 2, 8 },
                    { 23, 4, 9 },
                    { 23, 5, 9 },
                    { 23, 26, 8 },
                    { 23, 28, 10 },
                    { 24, 1, 6 },
                    { 24, 3, 7 },
                    { 24, 9, 7 },
                    { 24, 21, 8 },
                    { 25, 1, 6 },
                    { 25, 4, 6 },
                    { 25, 11, 10 },
                    { 25, 12, 7 },
                    { 26, 1, 6 },
                    { 26, 4, 6 },
                    { 26, 11, 10 },
                    { 26, 12, 7 },
                    { 27, 1, 7 },
                    { 27, 3, 9 },
                    { 27, 19, 9 },
                    { 28, 1, 6 },
                    { 28, 2, 5 },
                    { 28, 32, 10 },
                    { 29, 1, 6 },
                    { 29, 20, 8 },
                    { 29, 30, 6 },
                    { 29, 33, 10 },
                    { 30, 4, 5 },
                    { 30, 6, 10 },
                    { 30, 34, 10 },
                    { 31, 1, 5 },
                    { 31, 13, 6 },
                    { 31, 15, 10 },
                    { 32, 1, 6 },
                    { 32, 35, 9 },
                    { 32, 36, 10 }
                });

            migrationBuilder.InsertData(
                table: "LabTestSampleTypes",
                columns: new[] { "LabTestId", "SampleTypeId" },
                values: new object[,]
                {
                    { 26, 10 },
                    { 26, 11 },
                    { 27, 10 },
                    { 28, 2 },
                    { 29, 2 },
                    { 30, 10 },
                    { 30, 11 },
                    { 31, 2 },
                    { 31, 3 },
                    { 32, 2 },
                    { 33, 2 },
                    { 34, 2 },
                    { 35, 2 },
                    { 36, 2 },
                    { 37, 13 },
                    { 38, 12 },
                    { 39, 4 },
                    { 40, 5 },
                    { 40, 13 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 3, 6 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 3, 13 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 5, 6 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 5, 7 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 11, 9 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 11, 12 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 12, 12 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 12, 25 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 13, 21 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 14, 22 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 15, 23 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 16, 24 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 22, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 22, 14 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 22, 15 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 22, 26 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 22, 27 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 22, 28 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 22, 29 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 23, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 23, 14 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 23, 15 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 23, 30 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 24, 31 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 24, 32 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 25, 14 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 25, 33 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 26, 14 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 26, 34 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 27, 35 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 28, 36 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 29, 37 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 30, 38 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 31, 39 });

            migrationBuilder.DeleteData(
                table: "DiseaseLabTests",
                keyColumns: new[] { "DiseaseId", "LabTestId" },
                keyValues: new object[] { 32, 40 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 3, 3 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 3, 9 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 5, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 5, 6 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 5, 8 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 5, 20 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 7, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 7, 2 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 7, 5 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 7, 12 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 9, 21 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 10, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 10, 3 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 10, 18 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 11, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 11, 2 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 11, 13 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 11, 14 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 12, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 12, 13 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 12, 14 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 14, 11 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 14, 12 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 14, 22 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 15, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 15, 11 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 15, 21 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 15, 26 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 16, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 16, 3 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 16, 18 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 17, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 17, 14 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 17, 30 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 18, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 18, 16 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 18, 22 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 19, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 19, 18 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 20, 15 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 20, 19 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 21, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 21, 16 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 21, 18 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 22, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 22, 2 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 22, 4 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 22, 5 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 22, 12 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 22, 20 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 22, 22 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 22, 23 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 22, 26 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 22, 27 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 22, 28 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 22, 29 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 23, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 23, 2 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 23, 4 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 23, 5 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 23, 26 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 23, 28 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 24, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 24, 3 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 24, 9 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 24, 21 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 25, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 25, 4 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 25, 11 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 25, 12 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 26, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 26, 4 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 26, 11 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 26, 12 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 27, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 27, 3 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 27, 19 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 28, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 28, 2 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 28, 32 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 29, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 29, 20 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 29, 30 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 29, 33 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 30, 4 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 30, 6 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 30, 34 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 31, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 31, 13 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 31, 15 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 32, 1 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 32, 35 });

            migrationBuilder.DeleteData(
                table: "DiseaseSymptoms",
                keyColumns: new[] { "DiseaseId", "SymptomId" },
                keyValues: new object[] { 32, 36 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 26, 10 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 26, 11 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 27, 10 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 28, 2 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 29, 2 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 30, 10 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 30, 11 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 31, 2 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 31, 3 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 32, 2 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 33, 2 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 34, 2 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 35, 2 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 36, 2 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 37, 13 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 38, 12 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 39, 4 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 40, 5 });

            migrationBuilder.DeleteData(
                table: "LabTestSampleTypes",
                keyColumns: new[] { "LabTestId", "SampleTypeId" },
                keyValues: new object[] { 40, 13 });

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "SampleTypes",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "SampleTypes",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "SampleTypes",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "SampleTypes",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "Id",
                keyValue: 36);
        }
    }
}
