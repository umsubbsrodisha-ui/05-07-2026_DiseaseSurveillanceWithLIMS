using Microsoft.Extensions.DependencyInjection;
using Surveillance.Application.Interfaces.Services;
using Surveillance.ML.Services;

namespace Surveillance.ML
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddSurveillanceMl(this IServiceCollection services)
        {
            services.AddSingleton<IWardOutbreakRiskPredictionService, MlNetWardOutbreakRiskPredictionService>();

            return services;
        }
    }
}
