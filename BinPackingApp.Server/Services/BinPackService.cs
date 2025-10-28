using BinPackingApp.Server.Models;

namespace BinPackingApp.Server.Services
{
    public class BinPackService : IBinPackService
    {
        private readonly IFleetApiService _apiService;

        private Dictionary<Guid, Vessel> _vessels = [];

        public Vessel[] GetAnchorageVessels() => [.. _vessels.Values.Where(x => x.IsAtAnchorage)];
        public Vessel[] GetAvailableVessels() => [.. _vessels.Values.Where(x => !x.IsAtAnchorage)];

        public bool IsLoading { get; private set; } = true;
        public Dimensions AnchorageSize { get; private set; } = new Dimensions();
        public Guid? DraggingVesselId { get; set; }

        public BinPackService(IFleetApiService apiService)
        {
            _apiService = apiService;
        }

        /// <summary>
        /// Returns overall count of available vessels groupped by designation
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, int> GetOverallStatus() =>
            GetAvailableVessels().GroupBy(x => x.ShipDesignation).ToDictionary(g => g.Key, g => g.Count());

        /// <summary>
        /// Tries to get vessel by vesselId
        /// </summary>
        /// <param name="vesselId"></param>
        /// <param name="vessel"></param>
        /// <returns></returns>
        public bool TryGetVessel(Guid vesselId, out Vessel vessel)
        {
            return _vessels.TryGetValue(vesselId, out vessel);
        }

        /// <summary>
        /// Drops vessel at anchorage if no collisions
        /// </summary>
        /// <param name="vesselId"></param>
        /// <param name="coordinates"></param>
        public void DropVessel(Guid vesselId, DropCoordinates coordinates)
        {
            if (!TryGetVessel(vesselId, out var vessel))
            {
                return;
            }

            var gridCoordinates = new GridCoordinates
            {
                RowStart = coordinates.Row,
                RowEnd = coordinates.Row + vessel.Height,
                ColStart = coordinates.Col,
                ColEnd = coordinates.Col + vessel.Width
            };
            if (!VesselCanBeDropped(vesselId, gridCoordinates))
            {
                // Vessel can't be dropped, so do not update coordinate
                return;
            }

            vessel.IsAtAnchorage = true;
            vessel.GridCoordinates = gridCoordinates;
        }

        /// <summary>
        /// Rotates vessel both inside (if no collissions) and outside anchorage
        /// </summary>
        /// <param name="vessel"></param>
        public void RotateVessel(Vessel vessel)
        {
            // reverse width and hight in coordinates
            var newGridCoordinates = new GridCoordinates
            {
                RowStart = vessel.GridCoordinates.RowStart,
                RowEnd = vessel.GridCoordinates.RowStart + vessel.Width,
                ColStart = vessel.GridCoordinates.ColStart,
                ColEnd = vessel.GridCoordinates.ColStart + vessel.Height
            };
            // rotate is allowed at anchorage if not collisions or outside anchorage without limitations
            if (VesselCanBeDropped(vessel.Id, newGridCoordinates) || !vessel.IsAtAnchorage)
            {
                vessel.IsRotated = !vessel.IsRotated;
                vessel.GridCoordinates = newGridCoordinates;
            }
        }

        /// <summary>
        /// Checks whether vessel can be placed at anchorage with possible coordinates
        /// </summary>
        /// <param name="vesselId"></param>
        /// <param name="possibleCoordinates"></param>
        /// <returns></returns>
        protected bool VesselCanBeDropped(Guid vesselId, GridCoordinates possibleCoordinates)
        {
            var anyCollision = IsBoundaryCollision(possibleCoordinates) ||
                IsAnyVesselOverlap(vesselId, possibleCoordinates);
            return !anyCollision;
        }

        /// <summary>
        /// Checks possible vessel coordinates for collision with other vessels at anchorage
        /// </summary>
        /// <param name="vesselId"></param>
        /// <param name="possibleCoordinates"></param>
        /// <returns></returns>
        private bool IsAnyVesselOverlap(Guid vesselId, GridCoordinates possibleCoordinates)
        {
            var anchorageVessels = GetAnchorageVessels().Where(x => x.Id != vesselId).ToArray();
            return anchorageVessels.Any(x => GridCoordinates.HasOverlap(x.GridCoordinates, possibleCoordinates));
        }

        /// <summary>
        /// Checks possible vessel coordinates for collision with anchorage sides
        /// </summary>
        /// <param name="coord"></param>
        /// <returns></returns>
        private bool IsBoundaryCollision(GridCoordinates coord) =>
            coord.ColStart < 0 ||
            coord.RowStart < 0 ||
            coord.RowEnd > AnchorageSize.Height ||
            coord.ColEnd > AnchorageSize.Width;

        /// <summary>
        /// Load anchorage and vessels data from api
        /// </summary>
        /// <returns></returns>
        public async Task LoadInitialDataAsync()
        {
            IsLoading = true;

            var data = await _apiService.GetRandomFleetAsync();

            AnchorageSize = data.AnchorageSize;
            _vessels = data
                .Fleets
                .SelectMany(ConvertFleetItemToVessel)
                .ToDictionary(x => x.Id, x => x);

            IsLoading = false;
        }

        private Vessel[] ConvertFleetItemToVessel(FleetItem item) =>
            [.. Enumerable.Range(1, item.ShipCount).Select(_ => new Vessel(item.ShipDesignation, item.Size))];
        
    }
}
