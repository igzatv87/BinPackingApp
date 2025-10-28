namespace BinPackingApp.Server.Models
{
    public class GridCoordinates
    {
        public int RowStart { get; set; }
        public int RowEnd { get; set; }
        public int ColStart { get; set; }
        public int ColEnd { get; set; }

        public static bool HasOverlap(GridCoordinates a, GridCoordinates b)
        {
            bool noOverlap =
                a.ColEnd <= b.ColStart ||
                a.ColStart >= b.ColEnd ||
                a.RowEnd <= b.RowStart ||
                a.RowStart >= b.RowEnd;

            return !noOverlap;
        }
    }
}
