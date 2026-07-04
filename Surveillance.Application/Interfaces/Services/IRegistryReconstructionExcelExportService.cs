using Surveillance.Application.DTOs;

namespace Surveillance.Application.Interfaces.Services
{
    public interface IRegistryReconstructionExcelExportService
    {
        byte[] ExportToExcel(RegistryReconstructionResultDto result);
    }
}