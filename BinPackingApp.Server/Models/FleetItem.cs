using System.Text.Json.Serialization;

namespace BinPackingApp.Server.Models
{
    public class FleetItem
    {
        [JsonPropertyName("singleShipDimensions")]
        public Dimensions Size { get; set; }
        public string ShipDesignation { get; set; }
        public int ShipCount { get; set; }
    }
}
