using Surveillance.Application.DTOs;
using Surveillance.Application.Interfaces.Services;

namespace Surveillance.Infrastructure.Services.RegistryReconstruction
{
    public class LocalRegistryReconstructionService : IRegistryReconstructionService
    {
        public async Task<RegistryReconstructionResultDto> ReconstructAsync(
            Stream fileStream,
            string fileName,
            CancellationToken cancellationToken = default)
        {
            using var reader = new StreamReader(fileStream);

            var rawText = await reader.ReadToEndAsync(cancellationToken);

            var rows = rawText
                .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)
                .Select(line => line
                    .Split(',', '\t', '|')
                    .Select(cell => cell.Trim())
                    .ToList())
                .Where(row => row.Any(cell => !string.IsNullOrWhiteSpace(cell)))
                .ToList();

            var result = new RegistryReconstructionResultDto
            {
                SourceFileName = fileName,
                RawText = rawText,
                Rows = rows
            };

            if (!rows.Any())
            {
                result.Warnings.Add("No readable rows found in the uploaded file.");
            }

            return result;
        }
    }
}