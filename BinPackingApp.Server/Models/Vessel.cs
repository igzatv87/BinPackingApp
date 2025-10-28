namespace BinPackingApp.Server.Models
{
    public class Vessel
    {
        public int Width => IsRotated ? Size.Height : Size.Width;
        public int Height => IsRotated ? Size.Width : Size.Height;
        public Guid Id { get; } = Guid.NewGuid();
        public string ShipDesignation { get; set; }
        public Dimensions Size { get; }
        public GridCoordinates GridCoordinates { get; set; }
        public bool IsAtAnchorage { get; set; }
        public bool IsRotated { get; set; }

        public Vessel(string shipDesignation, Dimensions size)
        {
            ShipDesignation = shipDesignation;
            Size = size;
            GridCoordinates = new GridCoordinates
            {
                RowEnd = Size.Height,
                ColEnd = Size.Width
            };
        }

        public Vessel(string shipDesignation, Dimensions size, Guid id)
        {
            Id = id;
            ShipDesignation = shipDesignation;
            Size = size;
            GridCoordinates = new GridCoordinates
            {
                RowEnd = Size.Height,
                ColEnd = Size.Width
            };
        }
    }
}
