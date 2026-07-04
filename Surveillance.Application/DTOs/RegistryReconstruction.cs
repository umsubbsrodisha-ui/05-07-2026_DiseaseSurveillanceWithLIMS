using System.Collections.Generic;

namespace Surveillance.Application.DTOs
{
    public class RegistryReconstructionResultDto
    {
        public string SourceFileName { get; set; } = string.Empty;

        // Complete OCR text output
        public string RawText { get; set; } = string.Empty;

        // Reconstructed table rows
        public List<List<string>> Rows { get; set; } = new();

        // OCR warnings/errors
        public List<string> Warnings { get; set; } = new();

        // Useful later for UI display
        public bool HasData => Rows.Count > 0;
    }
}