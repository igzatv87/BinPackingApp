using BinPackingApp.Server.Models;
using BinPackingApp.Server.Services;

namespace BinPackinApp.Tests
{
    internal class FleetApiServiceMock : IFleetApiService
    {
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
