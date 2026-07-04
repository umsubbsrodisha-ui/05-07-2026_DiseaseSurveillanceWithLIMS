using System.Net;
using Microsoft.AspNetCore.Hosting;
using Moq;
using Surveillance.Infrastructure.Services;

namespace Surveillance.Infrastructure.Tests;

using Microsoft.Extensions.Logging.Abstractions;

public class GisServiceTests
{
    [Fact]
    public async Task GeocodeAsync_Should_Return_False_For_Empty_Address()
    {
        var client = new HttpClient();
       // var service = new NominatimGeocodingService(client);
        var service = new NominatimGeocodingService(
    client,
    NullLogger<NominatimGeocodingService>.Instance);
        var result = await service.GeocodeAsync("");

        Assert.False(result.Success);
        Assert.Contains("empty", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GeocodeAsync_Should_Return_False_When_No_Result_Found()
    {
        var handler = new FakeHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("[]")
            });

        var client = new HttpClient(handler);
        // var service = new NominatimGeocodingService(client);
        var service = new NominatimGeocodingService(
     client,
     NullLogger<NominatimGeocodingService>.Instance);
        var result = await service.GeocodeAsync("unknown address");

        Assert.False(result.Success);
        Assert.Contains("not found", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GeocodeAsync_Should_Return_Coordinates_When_Result_Found()
    {
        var json = """
[
  {
    "lat": "20.2961",
    "lon": "85.8245",
    "display_name": "Bhubaneswar, Odisha, India"
  }
]
""";

        var handler = new FakeHttpMessageHandler(request =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Contains("nominatim.openstreetmap.org", request.RequestUri!.ToString());
            Assert.Contains("format=jsonv2", request.RequestUri!.ToString());
            Assert.True(request.Headers.UserAgent.Any());

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json)
            };
        });

        var client = new HttpClient(handler);
       // var service = new NominatimGeocodingService(client);
        var service = new NominatimGeocodingService(
    client,
    NullLogger<NominatimGeocodingService>.Instance);
        var result = await service.GeocodeAsync("Bhubaneswar");

        Assert.True(result.Success);
        Assert.Equal(20.2961, result.Latitude);
        Assert.Equal(85.8245, result.Longitude);
        Assert.Equal("Bhubaneswar, Odisha, India", result.DisplayName);
    }

    [Fact]
    public async Task GeocodeAsync_Should_Return_Error_When_Http_Fails()
    {
        var handler = new FakeHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.InternalServerError));

        var client = new HttpClient(handler);
        // var service = new NominatimGeocodingService(client);
        var service = new NominatimGeocodingService(
     client,
     NullLogger<NominatimGeocodingService>.Instance);
        var result = await service.GeocodeAsync("Bhubaneswar");

        Assert.False(result.Success);
        Assert.False(string.IsNullOrWhiteSpace(result.ErrorMessage));
    }

    [Fact]
    public async Task WardDetection_Should_Return_Error_When_GeoJson_File_Missing()
    {
        var webRoot = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

        var env = new Mock<IWebHostEnvironment>();
        env.Setup(x => x.WebRootPath).Returns(webRoot);

        var service = new WardBoundaryService(env.Object);

        var result = await service.DetectWardAsync(20.2961, 85.8245);

        Assert.False(result.Success);
        Assert.Contains("not found", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task WardDetection_Should_Return_Ward_When_Point_Is_Inside_Polygon()
    {
        var webRoot = CreateTempWardGeoJson("""
{
  "type": "FeatureCollection",
  "features": [
    {
      "type": "Feature",
      "properties": {
        "wardno": "W10",
        "municipalzone": "South East Zone"
      },
      "geometry": {
        "type": "Polygon",
        "coordinates": [
          [
            [85.0, 20.0],
            [86.0, 20.0],
            [86.0, 21.0],
            [85.0, 21.0],
            [85.0, 20.0]
          ]
        ]
      }
    }
  ]
}
""");

        try
        {
            var env = new Mock<IWebHostEnvironment>();
            env.Setup(x => x.WebRootPath).Returns(webRoot);

            var service = new WardBoundaryService(env.Object);

            var result = await service.DetectWardAsync(20.5, 85.5);

            Assert.True(result.Success);
            Assert.Equal("10", result.WardNo);
            Assert.Equal("South East Zone", result.MunicipalZone);
        }
        finally
        {
            Directory.Delete(webRoot, recursive: true);
        }
    }

    [Fact]
    public async Task WardDetection_Should_Return_NotFound_When_Point_Is_Outside_Polygon()
    {
        var webRoot = CreateTempWardGeoJson("""
{
  "type": "FeatureCollection",
  "features": [
    {
      "type": "Feature",
      "properties": {
        "wardno": "W10",
        "municipalzone": "South East Zone"
      },
      "geometry": {
        "type": "Polygon",
        "coordinates": [
          [
            [85.0, 20.0],
            [86.0, 20.0],
            [86.0, 21.0],
            [85.0, 21.0],
            [85.0, 20.0]
          ]
        ]
      }
    }
  ]
}
""");

        try
        {
            var env = new Mock<IWebHostEnvironment>();
            env.Setup(x => x.WebRootPath).Returns(webRoot);

            var service = new WardBoundaryService(env.Object);

            var result = await service.DetectWardAsync(30.0, 90.0);

            Assert.False(result.Success);
            Assert.Contains("not found", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            Directory.Delete(webRoot, recursive: true);
        }
    }

    [Fact]
    public async Task WardDetection_Should_Ignore_NonPolygon_Geometry()
    {
        var webRoot = CreateTempWardGeoJson("""
{
  "type": "FeatureCollection",
  "features": [
    {
      "type": "Feature",
      "properties": {
        "wardno": "W10",
        "municipalzone": "South East Zone"
      },
      "geometry": {
        "type": "Point",
        "coordinates": [85.5, 20.5]
      }
    }
  ]
}
""");

        try
        {
            var env = new Mock<IWebHostEnvironment>();
            env.Setup(x => x.WebRootPath).Returns(webRoot);

            var service = new WardBoundaryService(env.Object);

            var result = await service.DetectWardAsync(20.5, 85.5);

            Assert.False(result.Success);
            Assert.Contains("not found", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            Directory.Delete(webRoot, recursive: true);
        }
    }

    [Fact]
    public async Task WardDetection_Should_Return_Error_When_GeoJson_Is_Invalid()
    {
        var webRoot = CreateTempWardGeoJson("invalid-json");

        try
        {
            var env = new Mock<IWebHostEnvironment>();
            env.Setup(x => x.WebRootPath).Returns(webRoot);

            var service = new WardBoundaryService(env.Object);

            var result = await service.DetectWardAsync(20.5, 85.5);

            Assert.False(result.Success);
            Assert.False(string.IsNullOrWhiteSpace(result.ErrorMessage));
        }
        finally
        {
            Directory.Delete(webRoot, recursive: true);
        }
    }

    private static string CreateTempWardGeoJson(string json)
    {
        var webRoot = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var dataDir = Path.Combine(webRoot, "data");

        Directory.CreateDirectory(dataDir);

        File.WriteAllText(Path.Combine(dataDir, "bmc-wards-latest.json"), json);

        return webRoot;
    }

    private sealed class FakeHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _handler;

        public FakeHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> handler)
        {
            _handler = handler;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(_handler(request));
        }
    }
}
