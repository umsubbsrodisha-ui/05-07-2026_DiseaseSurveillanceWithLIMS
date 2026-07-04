using Microsoft.Extensions.Logging;
using Surveillance.Application.DTOs;
using Surveillance.Application.Interfaces.Services;
using Surveillance.Domain.Entities;
using Surveillance.Infrastructure.Services;
using System.Text.Json;

namespace Surveillance.Infrastructure.Services
{
    public class NominatimGeocodingService : IGeocodingService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<NominatimGeocodingService> _logger;


        public NominatimGeocodingService(HttpClient httpClient, ILogger<NominatimGeocodingService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<GeocodingResultDto> GeocodeAsync(
            string address,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(address))
                {
                    return new GeocodingResultDto
                    {
                        Success = false,
                        ErrorMessage = "Address is empty."
                    };
                }

                //var url =
                //    $"https://nominatim.openstreetmap.org/search" +
                //    $"?q={Uri.EscapeDataString(address)}" +
                //    $"&format=jsonv2&limit=1";
                var url =
    $"https://nominatim.openstreetmap.org/search" +
    $"?q={Uri.EscapeDataString(address)}" +
    $"&format=jsonv2" +
    $"&limit=5" +
    $"&countrycodes=in" +
    $"&addressdetails=1" +
    $"&bounded=1" +
    $"&viewbox=85.70,20.42,85.95,20.18";
                var request = new HttpRequestMessage(
                    HttpMethod.Get,
                    url);

                request.Headers.Add(
                    "User-Agent",
                    "DiseaseSurveillanceSystem/1.0");

                var response =
                    await _httpClient.SendAsync(
                        request,
                        cancellationToken);

                response.EnsureSuccessStatusCode();

                var json =
                    await response.Content.ReadAsStringAsync(
                        cancellationToken);
               // Console.WriteLine(json);

                var results =
                    JsonSerializer.Deserialize<
                        List<NominatimResponse>>(json);

                var first = results?.FirstOrDefault();

                if (first == null)
                {
                    _logger.LogWarning(
                        "No geocoding result found for address: {Address}",
                        address);

                    return new GeocodingResultDto
                    {
                        Success = false,
                        ErrorMessage = "Address not found."
                    };
                }

                _logger.LogInformation(
                    "Geocoding selected. Address: {Address}, DisplayName: {DisplayName}, Lat: {Lat}, Lon: {Lon}",
                    address,
                    first.display_name,
                    first.lat,
                    first.lon);

                return new GeocodingResultDto
                {
                    Success = true,
                    Latitude = double.Parse(first.lat, System.Globalization.CultureInfo.InvariantCulture),
                    Longitude = double.Parse(first.lon, System.Globalization.CultureInfo.InvariantCulture),
                    DisplayName = first.display_name
                };

              
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,"Geocoding failed for address: {Address}",address);
                return new GeocodingResultDto
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }


    }
}