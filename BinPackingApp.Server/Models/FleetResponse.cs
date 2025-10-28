namespace BinPackingApp.Server.Models
{
    public class FleetApiResponse
    {
        public Dimensions AnchorageSize { get; set; }
        public FleetItem[] Fleets { get; set; } = [];
    }
}
