using System.Collections.Generic;
using System.Text.RegularExpressions;
using HaulHop.Cargo;
using HaulHop.Course;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace HaulHop.Tests.Cargo
{
    public sealed class CargoYardTests
    {
        private sealed class Piece : ICargo
        {
            public Vector3 Position
            {
                get => Pose.position;
                set => Pose = new Pose(value, Pose.rotation);
            }

            public Pose Pose { get; set; } = Pose.identity;
            public bool Held { get; set; }
            public bool IsPlank { get; set; } = true;
            public bool Locked { get; private set; }
            public int Put { get; private set; }
            public int Slid { get; private set; }

            public void PutAt(Pose pose)
            {
                Put++;
                Pose = pose;
            }

            public void Slide(Pose pose)
            {
                Slid++;
                Pose = pose;
            }

            public void Lock(Pose pose)
            {
                Locked = true;
                Pose = pose;
            }
        }

        private static readonly SeatCapture Capture = new SeatCapture(3.5f, 1.5f, 30f);

        private static readonly Pose[] Seats =
        {
            new Pose(new Vector3(20f, 0f, 0f), Quaternion.identity), new Pose(new Vector3(22.3f, 0f, 0f), Quaternion.identity),
        };

        private static CargoYard Yard(IReadOnlyList<ICargo> pieces) => new CargoYard(Homes, Seats, pieces, 8f, Capture, 3f);

        private static void Run(CargoYard yard, float seconds)
        {
            for (var time = 0f; time < seconds; time += 0.02f) yard.Step(0.02f);
        }

        [Test]
        public void APlankLetGoNearASeatSlidesIntoItAndStaysThere()
        {
            var pieces = new[] { new Piece(), new Piece() };
            var yard = Yard(pieces);
            pieces[0].Pose = new Pose(new Vector3(20.5f, 2f, -3f), Quaternion.Euler(0f, 195f, 0f));

            yard.Step(0.02f);
            yard.Step(0.02f);
            Assert.That(pieces[0].Locked, Is.False, "3.6 m to go at 3 m/s");
            Assert.That(pieces[0].Slid, Is.GreaterThan(0));
            Run(yard, 2f);

            Assert.That(pieces[0].Locked, Is.True);
            Assert.That(pieces[0].Position, Is.EqualTo(Seats[0].position));
            Assert.That(Quaternion.Angle(pieces[0].Pose.rotation, Quaternion.Euler(0f, 180f, 0f)), Is.LessThan(0.1f), "not spun round");

            pieces[0].Position = new Vector3(0f, -40f, 0f);
            yard.Step(0.02f);
            Assert.That(pieces[0].Put, Is.EqualTo(0), "a seated plank is left alone for good");
        }

        [Test]
        public void AHeldPlankIsNotTaken()
        {
            var pieces = new[] { new Piece { Held = true }, new Piece() };
            pieces[0].Position = Seats[0].position;
            Run(Yard(pieces), 0.5f);
            Assert.That(pieces[0].Slid, Is.EqualTo(0));
            Assert.That(pieces[0].Locked, Is.False);
        }

        [Test]
        public void ACrateLetGoOnASeatIsNotTaken()
        {
            var pieces = new[] { new Piece { IsPlank = false }, new Piece() };
            var letGoAt = Seats[0].position + new Vector3(0.4f, 1f, 0f);
            pieces[0].Position = letGoAt;
            Run(Yard(pieces), 2f);
            Assert.That(pieces[0].Slid, Is.EqualTo(0));
            Assert.That(pieces[0].Locked, Is.False);
            Assert.That(pieces[0].Position, Is.EqualTo(letGoAt));
        }

        [Test]
        public void ACrateThatFallsOffTheCourseGoesHomeToo()
        {
            var pieces = new[] { new Piece(), new Piece { IsPlank = false, Position = new Vector3(4f, -4f, 6f) } };
            Yard(pieces).Step(0.02f);
            Assert.That(pieces[1].Put, Is.EqualTo(1));
            Assert.That(pieces[1].Position, Is.EqualTo(Homes[1].position));
        }

        [Test]
        public void TwoPlanksDoNotShareASeat()
        {
            var pieces = new[] { new Piece(), new Piece() };
            pieces[0].Position = new Vector3(20.2f, 0f, 0f);
            pieces[1].Position = new Vector3(21.1f, 0f, 0f);
            Run(Yard(pieces), 2f);
            Assert.That(pieces[0].Position, Is.EqualTo(Seats[0].position));
            Assert.That(pieces[1].Position, Is.EqualTo(Seats[1].position), "its nearer seat is taken, so the other one");
        }

        private static readonly Pose[] Homes = { new Pose(new Vector3(1f, 2f, 3f), Quaternion.identity), new Pose(new Vector3(4f, 5f, 6f), Quaternion.identity) };

        [Test]
        public void EachPieceGoesToTheHomeOfItsNumber()
        {
            var pieces = new[] { new Piece(), new Piece() };
            Yard(pieces).PutAllHome();
            Assert.That(pieces[0].Position, Is.EqualTo(Homes[0].position));
            Assert.That(pieces[1].Position, Is.EqualTo(Homes[1].position));
        }

        [Test]
        public void OnlyWhatHasFallenFarBelowItsHomeGoesBack()
        {
            var pieces = new[] { new Piece { Position = new Vector3(1f, -5.9f, 3f) }, new Piece { Position = new Vector3(40f, -3.1f, 6f) } };
            Yard(pieces).Step(0.02f);
            Assert.That(pieces[0].Put, Is.EqualTo(0), "7.9 m below, still there to be fetched");
            Assert.That(pieces[1].Put, Is.EqualTo(1), "8.1 m below");
            Assert.That(pieces[1].Position, Is.EqualTo(Homes[1].position));
        }

        [Test]
        public void ACountThatDoesNotMatchIsAnError()
        {
            var pieces = new[] { new Piece() };
            LogAssert.Expect(LogType.Error, new Regex("2 plank homes and the scene 1 planks"));
            var yard = Yard(pieces);
            yard.PutAllHome();
            Assert.That(pieces[0].Position, Is.EqualTo(Homes[0].position), "what there is still goes home");
        }

        [Test]
        public void TheCoursesPlankMarkersAreTheHomesInOrder()
        {
            var size = new Vector3(2f, 0.4f, 11f);
            var markers = new List<CourseMarkerData>
            {
                new CourseMarkerData(MarkerKind.Plank, new Vector3(0f, 1f, 0f), 90f, 0f, size, 3),
                new CourseMarkerData(MarkerKind.PlankSeat, new Vector3(9f, 9f, 9f), 0f, 0f, size, 3),
                new CourseMarkerData(MarkerKind.Plank, new Vector3(0f, 1.4f, 0f), 90f, 0f, size, 3),
            };

            var homes = CargoHomes.From(markers);

            Assert.That(homes.Count, Is.EqualTo(2), "a seat is no home");
            Assert.That(homes[0].position.y, Is.EqualTo(1.22f).Within(1e-4f), "the plank's middle, a little clear of the floor");
            Assert.That(homes[1].position.y, Is.EqualTo(1.62f).Within(1e-4f));
            Assert.That(homes[0].rotation.eulerAngles.y, Is.EqualTo(90f).Within(1e-3f));
        }

        [Test]
        public void TheRavinesAndTheMinesSeatsAreInPlay()
        {
            var seats = CargoHomes.Seats(CourseLayout.Compute(CourseSpec.Horseshoe()).Markers);
            Assert.That(seats.Count, Is.EqualTo(4), "two over the ravine, then two over the mine's trench");
            Assert.That(Vector3.Distance(seats[0].position, seats[1].position), Is.EqualTo(2.3f).Within(1e-3f));
            Assert.That(Vector3.Distance(seats[2].position, seats[3].position), Is.EqualTo(2.3f).Within(1e-3f));
            Assert.That(Vector3.Distance(seats[0].position, seats[2].position), Is.GreaterThan(50f), "the stations lie far apart");
        }

        [Test]
        public void TheRavineAndTheMineStackTwoPlanksEachAndTheSeesawWaitsWithACrate()
        {
            var layout = CourseLayout.Compute(CourseSpec.Horseshoe());
            var homes = CargoHomes.From(layout.Markers);
            Assert.That(homes.Count, Is.EqualTo(5), "two planks, the crate, two planks: the order of the markers");
            Assert.That(homes[1].position.y - homes[0].position.y, Is.EqualTo(0.36f).Within(1e-4f));
            Assert.That(homes[4].position.y - homes[3].position.y, Is.EqualTo(0.36f).Within(1e-4f));
            var kinds = CargoHomes.Markers(layout.Markers).ConvertAll(m => m.Kind);
            Assert.That(kinds, Is.EqualTo(new[] { MarkerKind.Plank, MarkerKind.Plank, MarkerKind.Crate, MarkerKind.Plank, MarkerKind.Plank }));
        }

        [Test]
        public void ACrateOfAStationThatDoesNotWorkIsNoHome()
        {
            var size = Vector3.one * 1.6f;
            var markers = new List<CourseMarkerData>
            {
                new CourseMarkerData(MarkerKind.Crate, Vector3.zero, 0f, 0f, size, 4),
                new CourseMarkerData(MarkerKind.Crate, Vector3.up, 0f, 0f, size, 4, 0),
            };
            var homes = CargoHomes.From(markers);
            Assert.That(homes.Count, Is.EqualTo(1));
            Assert.That(homes[0].position.y, Is.EqualTo(1f + 0.8f + 0.02f).Within(1e-4f));
        }
    }
}
