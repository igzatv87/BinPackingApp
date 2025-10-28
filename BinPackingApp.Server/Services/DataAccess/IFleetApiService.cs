using BinPackingApp.Server.Models;

namespace BinPackingApp.Server.Services
{
    public interface IFleetApiService
    {
        Task<FleetApiResponse> GetRandomFleetAsync();
    }
}
