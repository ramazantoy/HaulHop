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
            public Vector3 Position { get; set; }
            public int Put { get; private set; }

            public void PutAt(Pose pose)
            {
                Put++;
                Position = pose.position;
            }
        }

        private static readonly Pose[] Homes = { new Pose(new Vector3(1f, 2f, 3f), Quaternion.identity), new Pose(new Vector3(4f, 5f, 6f), Quaternion.identity) };

        [Test]
        public void EachPieceGoesToTheHomeOfItsNumber()
        {
            var pieces = new[] { new Piece(), new Piece() };
            new CargoYard(Homes, pieces, 8f).PutAllHome();
            Assert.That(pieces[0].Position, Is.EqualTo(Homes[0].position));
            Assert.That(pieces[1].Position, Is.EqualTo(Homes[1].position));
        }

        [Test]
        public void OnlyWhatHasFallenFarBelowItsHomeGoesBack()
        {
            var pieces = new[] { new Piece { Position = new Vector3(1f, -5.9f, 3f) }, new Piece { Position = new Vector3(40f, -3.1f, 6f) } };
            new CargoYard(Homes, pieces, 8f).Step();
            Assert.That(pieces[0].Put, Is.EqualTo(0), "7.9 m below, still there to be fetched");
            Assert.That(pieces[1].Put, Is.EqualTo(1), "8.1 m below");
            Assert.That(pieces[1].Position, Is.EqualTo(Homes[1].position));
        }

        [Test]
        public void ACountThatDoesNotMatchIsAnError()
        {
            var pieces = new[] { new Piece() };
            LogAssert.Expect(LogType.Error, new Regex("2 plank homes and the scene 1 planks"));
            var yard = new CargoYard(Homes, pieces, 8f);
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
        public void TheRavineStacksTwoPlanksAndTheMineHasOnlyASeat()
        {
            var layout = CourseLayout.Compute(CourseSpec.Horseshoe());
            var homes = CargoHomes.From(layout.Markers);
            Assert.That(homes.Count, Is.EqualTo(2));
            Assert.That(homes[1].position.y - homes[0].position.y, Is.EqualTo(0.36f).Within(1e-4f));
        }
    }
}
