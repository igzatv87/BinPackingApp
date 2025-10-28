using BinPackingApp.Server.Models;

namespace BinPackingApp.Server.Services
{
    public class FleetApiService : IFleetApiService
    {
        private readonly HttpClient _http;
        public FleetApiService(HttpClient http) => _http = http;

        public async Task<FleetApiResponse> GetRandomFleetAsync()
        {
            return await _http.GetFromJsonAsync<FleetApiResponse>("/api/fleets/random");
        }
    }

    public class MockFleetApiService : IFleetApiService
    {
        private readonly HttpClient _http;
        public MockFleetApiService(HttpClient http) => _http = http;

        public async Task<FleetApiResponse> GetRandomFleetAsync() => new FleetApiResponse
        {
            AnchorageSize = new Dimensions
            {
                Width = 12,
                Height = 15
            },
            Fleets =
                [
                    new FleetItem
                    {
                        ShipCount = 2,
                        ShipDesignation = "LNG Unit",
                        Size = new Dimensions
                        {
                            Width = 6,
                            Height = 5
                        }
                    },
                    new FleetItem
                    {
                        ShipCount = 5,
                        ShipDesignation = "Science & Engineering Ship",
                        Size = new Dimensions
                        {
                            Width = 3,
                            Height = 12
                        }
                    }
                ]
        };
    }
}
