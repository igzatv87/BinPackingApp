using BinPackingApp.Server.Models;
using BinPackingApp.Server.Services;
using FluentAssertions;

namespace BinPackinApp.Tests
{
    internal class BinPackServiceTests
    {
        private BinPackService _binPackService;

        [SetUp]
        public async Task Setup()
        {
            _binPackService = new BinPackService(new FleetApiServiceMock());
            await _binPackService.LoadInitialDataAsync();
        }

        [Test]
        public void GetOverallStatus_AfterInit_ReturnsStatus()
        {
            var expected = new Dictionary<string, int> { { "LNG Unit", 2 }, { "Science & Engineering Ship", 5 } };

            var actual = _binPackService.GetOverallStatus();

            actual.Should().Equal(expected);
        }

        [Test]
        public void RotateVessel_OutsideAchorage_Rotates()
        {
            var vessel = _binPackService.GetAvailableVessels().First();
            var expected = new Vessel(vessel.ShipDesignation, vessel.Size, vessel.Id)
            {
                IsRotated = true,
                GridCoordinates = new GridCoordinates
                {
                    ColEnd = vessel.Size.Height,
                    RowEnd = vessel.Size.Width
                }
            };

            _binPackService.RotateVessel(vessel);

            vessel.Should().BeEquivalentTo(expected);
        }

        [Test]
        public void RotateVessel_RotateTwiceOutsideAchorage_ReturnsTheSameObject()
        {
            var vessel = _binPackService.GetAvailableVessels().First();
            var expected = new Vessel(vessel.ShipDesignation, vessel.Size, vessel.Id);

            _binPackService.RotateVessel(vessel);
            _binPackService.RotateVessel(vessel);

            vessel.Should().BeEquivalentTo(expected);
        }

        [Test]
        public void TryGetVessel_ExistingId_ReturnsVessel()
        {
            var expected = _binPackService.GetAvailableVessels().First();

            var exists = _binPackService.TryGetVessel(expected.Id, out var actual);

            exists.Should().BeTrue();
            actual.Should().BeEquivalentTo(expected);
        }

        [Test]
        public void TryGetVessel_NonExistingId_ReturnsNull()
        {
            var exists = _binPackService.TryGetVessel(Guid.Empty, out var actual);

            exists.Should().BeFalse();
            actual.Should().BeNull();
        }

        [TestCase(0, 0, true)] // left top corner
        [TestCase(0, 6, true)] // right top corner
        [TestCase(10, 0, true)] // left bottom corner
        [TestCase(10, 6, true)] // right bottom corner
        [TestCase(2, 2, true)] // somewhere inside
        public void DropVessel_ValidPlaceInsideAchorage_VesselStateChanges(int row, int col, bool isAtAnchorage)
        {
            var vessel = _binPackService.GetAvailableVessels().First();
            var expected = new Vessel(vessel.ShipDesignation, vessel.Size, vessel.Id)
            {
                GridCoordinates = new GridCoordinates
                {
                    ColStart = col,
                    RowStart = row,
                    ColEnd = col + vessel.Width,
                    RowEnd = row + vessel.Height
                },
                IsAtAnchorage = true
            };

            _binPackService.DropVessel(vessel.Id, new DropCoordinates { Row = row, Col = col });

            vessel.Should().BeEquivalentTo(expected);
            _binPackService.GetAnchorageVessels().Length.Should().Be(1);
            _binPackService.GetAvailableVessels().Length.Should().Be(6);
        }

        [TestCase(-1, -1)] // partially left top corner
        [TestCase(-1, 7)] // partially right top corner
        [TestCase(11, -1)] // partially left bottom corner
        [TestCase(11, 7)] // partially right bottom corner
        public void DropVessel_PartiallyInsideAchorage_VesselStateDoesNotChange(int row, int col)
        {
            var vessel = _binPackService.GetAvailableVessels().First();
            var expected = new Vessel(vessel.ShipDesignation, vessel.Size, vessel.Id);
            
            _binPackService.DropVessel(vessel.Id, new DropCoordinates { Row = row, Col = col });

            vessel.Should().BeEquivalentTo(expected);
            _binPackService.GetAnchorageVessels().Length.Should().Be(0);
            _binPackService.GetAvailableVessels().Length.Should().Be(7);
        }

        [TestCase(0, 4)] // overlaps top side
        [TestCase(4, 0)] // overlaps left side
        [TestCase(8, 4)] // overlaps bottom side
        [TestCase(4, 8)] // overlaps right side
        public void DropVessel_OverlapsOtherVessel_VesselStateDoesNotChange(int row, int col)
        {
            var available = _binPackService.GetAvailableVessels();
            var first = available[0];
            var vessel = available[1];
            var expected = new Vessel(vessel.ShipDesignation, vessel.Size, vessel.Id);

            _binPackService.DropVessel(first.Id, new DropCoordinates { Row = 4, Col = 4 }); // place one vessel at anchorage
            _binPackService.DropVessel(vessel.Id, new DropCoordinates { Row = row, Col = col });

            vessel.Should().BeEquivalentTo(expected);
            _binPackService.GetAnchorageVessels().Length.Should().Be(1);
            _binPackService.GetAvailableVessels().Length.Should().Be(6);
        }
    }
}
