using Surveillance.Application.DTOs;

namespace Surveillance.Application.Interfaces.Services
{
    public interface IRegistryReconstructionService
    {
        Task<RegistryReconstructionResultDto> ReconstructAsync(
            Stream fileStream,
            string fileName,
            CancellationToken cancellationToken = default);
    }
}