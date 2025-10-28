using BinPackingApp.Server.Models;

namespace BinPackingApp.Server.Services
{
    public interface IBinPackService
    {
        bool IsLoading { get; }
        Dimensions? AnchorageSize { get; }
        Guid? DraggingVesselId { get; set; }

        Dictionary<string, int> GetOverallStatus();
        Vessel[] GetAnchorageVessels();
        Vessel[] GetAvailableVessels();
        void DropVessel(Guid vesselId, DropCoordinates coordinates);
        void RotateVessel(Vessel vessel);
        bool TryGetVessel(Guid id, out Vessel vessel);
        Task LoadInitialDataAsync();
    }
}
