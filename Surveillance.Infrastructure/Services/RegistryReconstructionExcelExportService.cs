using ClosedXML.Excel;
using Surveillance.Application.DTOs;
using Surveillance.Application.Interfaces.Services;

namespace Surveillance.Infrastructure.Services.RegistryReconstruction
{
    public class RegistryReconstructionExcelExportService
        : IRegistryReconstructionExcelExportService
    {
        public byte[] ExportToExcel(RegistryReconstructionResultDto result)
        {
            using var workbook = new XLWorkbook();

            var worksheet = workbook.Worksheets.Add("Register");

            for (int rowIndex = 0; rowIndex < result.Rows.Count; rowIndex++)
            {
                var row = result.Rows[rowIndex];

                for (int colIndex = 0; colIndex < row.Count; colIndex++)
                {
                    worksheet.Cell(rowIndex + 1, colIndex + 1)
                        .Value = row[colIndex];
                }
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            return stream.ToArray();
        }
    }
}