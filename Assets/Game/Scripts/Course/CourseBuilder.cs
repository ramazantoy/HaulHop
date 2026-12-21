using AF.Core;
using HaulHop.Cargo;
using HaulHop.Stations;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// Builds the course under a <see cref="CourseRoot"/> from its config: geometry and markers from the layout, then the terrain.
    /// Everything under the root is thrown away first. Used by the inspector's Rebuild button, and at Play to try a changed config.
    /// </summary>
    public static class CourseBuilder
    {
        private const string STATIONS = "Stations";
        private const string BOUNDS = "Bounds";
        private const string MARKERS = "Markers";
        private const string LEDGES = "Ledges";
        private const string LEDGE = "Ledge";
        private const float PlateThickness = 0.06f;
        private const float SeatFrame = 0.12f;
        private const float ModelPlateThickness = 0.08f;
        private const float PlatformThickness = 0.3f;
        private const float SeesawFloorClearance = 0.02f;
        private const float SeesawPostWidth = 0.5f;
        private const float SeesawPostShare = 0.6f;
        private const float LeverHeight = 1.4f;
        private const float LeverArm = 1.6f;
        private const float PoleRadius = 0.12f;
        private const float PoleHeight = 4f;
        private const float DiskThickness = 0.05f;

        public static CourseLayout Rebuild(CourseRoot root)
        {
            var layout = CourseLayout.Compute(root.Config.Spec);
            Clear(root.transform);

            var stations = Group(root.transform, STATIONS);
            var stationGroups = new Transform[layout.Stations.Count];
            for (var i = 0; i < stationGroups.Length; i++) stationGroups[i] = Group(stations, $"{i + 1:00} {layout.Stations[i].NameKey}");

            var bounds = Group(root.transform, BOUNDS);
            foreach (var piece in layout.Pieces)
            {
                var parent = piece.Station < 0 ? bounds : stationGroups[piece.Station];
                CreatePiece(parent, piece, root.Palette.Surface(piece.Surface));
            }

            if (layout.Strips.Count > 0)
            {
                var ledges = Group(root.transform, LEDGES);
                foreach (var strip in layout.Strips) CreateLedge(ledges, strip, root.Palette);
            }

            var markers = Group(root.transform, MARKERS);
            foreach (var marker in layout.Markers) CreateMarker(markers, marker, root.Palette);

            var field = CourseTerrainBuilder.Build(root, layout);
            if (field != null && root.Decor != null) CourseDecorBuilder.Build(root, layout, field);
            root.MarkBuilt(layout.Hash);
            return layout;
        }

        private static void Clear(Transform root)
        {
            for (var i = root.childCount - 1; i >= 0; i--) Object.DestroyImmediate(root.GetChild(i).gameObject);
        }

        private static Transform Group(Transform parent, string name)
        {
            var group = new GameObject(name).transform;
            group.SetParent(parent, false);
            return group;
        }

        private static void CreatePiece(Transform parent, CoursePiece piece, Material material)
        {
            var go = new GameObject(piece.Kind.ToString());
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(piece.Center, piece.Rotation);
            go.transform.localScale = piece.Size;
            if (piece.IsVisible)
            {
                go.AddComponent<MeshFilter>().sharedMesh = CourseMeshes.Cube;
                go.AddComponent<MeshRenderer>().sharedMaterial = material;
            }
            if (piece.HasCollider) go.AddComponent<BoxCollider>();
        }

        /// <summary>A ledge as one mesh that is both seen and driven: sand on top, rock on its faces.</summary>
        private static void CreateLedge(Transform parent, CourseStrip strip, CoursePalette palette)
        {
            var shape = StripMesh.Build(strip);
            var mesh = new Mesh { name = LEDGE, subMeshCount = 2 };
            mesh.SetVertices(shape.Vertices);
            mesh.SetTriangles(shape.Top, 0);
            mesh.SetTriangles(shape.Faces, 1);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            var go = new GameObject(LEDGE);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterials = new[] { palette.Surface(CourseSurface.Sand), palette.Surface(CourseSurface.RockMid) };
            go.AddComponent<MeshCollider>().sharedMesh = mesh;
        }

        private static void CreateMarker(Transform parent, CourseMarkerData data, CoursePalette palette)
        {
            var go = new GameObject($"{data.Kind} {data.Station + 1:00}");
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(data.Position, Quaternion.Euler(0f, data.Yaw, 0f));
            go.AddComponent<CourseMarker>().Set(data.Kind, data.Station, data.Radius, data.Size, data.Link);

            switch (data.Kind)
            {
                case MarkerKind.PlateTruck: AddPlate(go, data, palette.PlateTruck, palette, data.Link != CourseMarkerData.NoLink); break;
                case MarkerKind.PlateBuggy: AddPlate(go, data, palette.PlateBuggy, palette, data.Link != CourseMarkerData.NoLink); break;
                case MarkerKind.FinishTruck: AddPlate(go, data, palette.PlateTruck, palette, true); break;
                case MarkerKind.FinishBuggy: AddPlate(go, data, palette.PlateBuggy, palette, true); break;
                case MarkerKind.PlankSeat when data.Link != CourseMarkerData.NoLink: AddSeat(go, data.Size, palette); break;
                case MarkerKind.Gate when data.Link != CourseMarkerData.NoLink: AddGate(go, data.Size, palette); break;
                case MarkerKind.Elevator when data.Link != CourseMarkerData.NoLink: AddElevator(go, data.Size, palette); break;
                case MarkerKind.Lever when data.Link != CourseMarkerData.NoLink: AddLever(go, data.Radius, palette); break;
                case MarkerKind.Seesaw when data.Link != CourseMarkerData.NoLink: AddSeesaw(go, data.Size, data.Radius, palette); break;
                case MarkerKind.CheckpointTruck:
                case MarkerKind.CheckpointBuggy:
                case MarkerKind.MidpointTruck:
                case MarkerKind.MidpointBuggy:
                    AddDisk(go.transform, data.Radius, DiskThickness, palette.Checkpoint);
                    AddPole(go.transform, palette);
                    break;
            }
        }

        /// <summary>A plate is a disk; one that works something (or ends the course) also gets the part that shows whether it does.</summary>
        private static void AddPlate(GameObject marker, CourseMarkerData data, Material material, CoursePalette palette, bool works)
        {
            var disk = AddDisk(marker.transform, data.Radius, PlateThickness, material);
            if (palette.PlateMesh != null && works) DressPlate(disk, data.Radius, palette);
            if (works) marker.AddComponent<MechanismPlate>().Configure(disk.GetComponent<Renderer>());
        }

        /// <summary>The plate's model in place of the plain disk: laid flat, as wide as the plate and as thick as a plate is.</summary>
        private static void DressPlate(GameObject disk, float radius, CoursePalette palette)
        {
            var bounds = palette.PlateMesh.bounds;
            var scale = new Vector3(radius * 2f / bounds.size.x, ModelPlateThickness / bounds.size.y, radius * 2f / bounds.size.z);
            disk.transform.localScale = scale;
            disk.transform.localPosition = new Vector3(0f, ModelPlateThickness * 0.5f - bounds.center.y * scale.y, 0f);
            disk.GetComponent<MeshFilter>().sharedMesh = palette.PlateMesh;
            disk.GetComponent<MeshRenderer>().sharedMaterial = palette.PlateMaterial;
        }

        /// <summary>The leaf of a gate that opens: a solid kinematic box standing in the gate, lifted by its <see cref="MechanismLift"/>.</summary>
        private static void AddGate(GameObject marker, Vector3 size, CoursePalette palette)
        {
            var material = palette.Surface(CourseSurface.Wood);
            var leaf = new GameObject("Leaf");
            leaf.transform.SetParent(marker.transform, false);
            leaf.transform.localPosition = new Vector3(0f, size.y * 0.5f, size.z * 0.5f);
            leaf.transform.localScale = size;
            leaf.AddComponent<MeshFilter>().sharedMesh = CourseMeshes.Cube;
            leaf.AddComponent<MeshRenderer>().sharedMaterial = material;
            leaf.AddComponent<BoxCollider>();
            if (palette.GateMesh != null)
            {
                // The model sits in a child that undoes the leaf's scale, so that it comes out as big as the leaf.
                var bounds = palette.GateMesh.bounds;
                var fit = new Vector3(1f / bounds.size.x, 1f / bounds.size.y, 1f / bounds.size.z);
                var model = new GameObject("Model");
                model.transform.SetParent(leaf.transform, false);
                model.transform.localScale = fit;
                model.transform.localPosition = -Vector3.Scale(bounds.center, fit);
                model.AddComponent<MeshFilter>().sharedMesh = palette.GateMesh;
                model.AddComponent<MeshRenderer>().sharedMaterial = palette.GateMaterial;
                Object.DestroyImmediate(leaf.GetComponent<MeshRenderer>());
                Object.DestroyImmediate(leaf.GetComponent<MeshFilter>());
            }
            var body = leaf.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            marker.AddComponent<MechanismLift>().Configure(body, size, new Vector3(0f, size.y * 0.5f, size.z * 0.5f), -1f, false);
        }

        /// <summary>
        /// An elevator: a flat kinematic platform at the marker's foot that lifts as high as the marker's height, which is the top of
        /// the cliff it climbs. The marker's size is the platform's width and length.
        /// </summary>
        private static void AddElevator(GameObject marker, Vector3 size, CoursePalette palette)
        {
            var platform = new GameObject("Platform");
            platform.transform.SetParent(marker.transform, false);
            var rest = new Vector3(0f, PlatformThickness * 0.5f, 0f);
            platform.transform.localPosition = rest;
            var body = new Vector3(size.x, PlatformThickness, size.z);
            platform.transform.localScale = body;
            platform.AddComponent<MeshFilter>().sharedMesh = CourseMeshes.Cube;
            platform.AddComponent<MeshRenderer>().sharedMaterial = palette.Surface(CourseSurface.Metal);
            platform.AddComponent<BoxCollider>();
            if (palette.ElevatorMesh != null)
            {
                // The model sits in a child that undoes the platform's scale, so it comes out as big as the platform.
                var bounds = palette.ElevatorMesh.bounds;
                var fit = new Vector3(1f / bounds.size.x, 1f / bounds.size.y, 1f / bounds.size.z);
                var model = new GameObject("Model");
                model.transform.SetParent(platform.transform, false);
                model.transform.localScale = fit;
                model.transform.localPosition = -Vector3.Scale(bounds.center, fit);
                model.AddComponent<MeshFilter>().sharedMesh = palette.ElevatorMesh;
                model.AddComponent<MeshRenderer>().sharedMaterial = palette.ElevatorMaterial;
                Object.DestroyImmediate(platform.GetComponent<MeshRenderer>());
                Object.DestroyImmediate(platform.GetComponent<MeshFilter>());
            }
            var rigid = platform.AddComponent<Rigidbody>();
            rigid.isKinematic = true;
            rigid.interpolation = RigidbodyInterpolation.Interpolate;
            marker.AddComponent<MechanismLift>().Configure(rigid, body, rest, size.y - PlatformThickness, true);
        }

        /// <summary>
        /// A seesaw: a post and a kinematic board on it, leaning at rest with its low end towards the entry. The marker's size is the
        /// board's width, thickness and length and its radius how far it leans (degrees); the post is as high as that makes the low
        /// end just clear the floor.
        /// </summary>
        private static void AddSeesaw(GameObject marker, Vector3 size, float angle, CoursePalette palette)
        {
            var pivotHeight = size.z * 0.5f * Mathf.Sin(angle * Mathf.Deg2Rad) + size.y * 0.5f + SeesawFloorClearance;

            var post = new GameObject("Post");
            post.transform.SetParent(marker.transform, false);
            post.transform.localPosition = Vector3.up * (pivotHeight * 0.5f);
            post.transform.localScale = new Vector3(SeesawPostWidth, pivotHeight * 0.5f, SeesawPostWidth);
            post.AddComponent<MeshFilter>().sharedMesh = CourseMeshes.Cylinder;
            post.AddComponent<MeshRenderer>().sharedMaterial = palette.Surface(CourseSurface.Metal);
            if (palette.SeesawPostMesh != null) DressPost(post, pivotHeight, size.x * SeesawPostShare, palette);

            var board = new GameObject("Board");
            board.transform.SetParent(marker.transform, false);
            board.transform.localPosition = Vector3.up * pivotHeight;
            board.transform.localRotation = Quaternion.Euler(-angle, 0f, 0f);
            board.AddComponent<BoxCollider>().size = size;
            var look = new GameObject("Look");
            look.transform.SetParent(board.transform, false);
            look.transform.localScale = size;
            look.AddComponent<MeshFilter>().sharedMesh = CourseMeshes.Cube;
            look.AddComponent<MeshRenderer>().sharedMaterial = palette.Surface(CourseSurface.Wood);
            if (palette.SeesawBoardMesh != null) DressBoard(look, size, palette);
            var body = board.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            marker.AddComponent<MechanismSeesaw>().Configure(body, size, angle);
        }

        /// <summary>The board's model in place of the plain box: its long axis is Z in the model, as the board's, stretched to the board's size.</summary>
        private static void DressBoard(GameObject look, Vector3 size, CoursePalette palette)
        {
            var bounds = palette.SeesawBoardMesh.bounds;
            var scale = new Vector3(size.x / bounds.size.x, size.y / bounds.size.y, size.z / bounds.size.z);
            // The model sits in a child of the board itself, not of the box that is scaled to the board's size.
            var model = new GameObject("Model");
            model.transform.SetParent(look.transform.parent, false);
            model.transform.localScale = scale;
            model.transform.localPosition = -Vector3.Scale(bounds.center, scale);
            model.AddComponent<MeshFilter>().sharedMesh = palette.SeesawBoardMesh;
            model.AddComponent<MeshRenderer>().sharedMaterial = palette.SeesawBoardMaterial;
            Object.DestroyImmediate(look);
        }

        /// <summary>The post's model in place of the cylinder: standing on the floor, as high as the pivot and as wide as asked, as deep as it is wide.</summary>
        private static void DressPost(GameObject post, float height, float width, CoursePalette palette)
        {
            var bounds = palette.SeesawPostMesh.bounds;
            var scale = new Vector3(width / bounds.size.x, height / bounds.size.y, width / bounds.size.z);
            post.transform.localScale = scale;
            post.transform.localPosition = new Vector3(0f, -(bounds.min.y) * scale.y, 0f);
            post.GetComponent<MeshFilter>().sharedMesh = palette.SeesawPostMesh;
            post.GetComponent<MeshRenderer>().sharedMaterial = palette.SeesawPostMaterial;
        }

        /// <summary>A lever: a disk to stand on, a post and an arm that swings from it. The arm turns about the marker's X axis.</summary>
        private static void AddLever(GameObject marker, float radius, CoursePalette palette)
        {
            var disk = AddDisk(marker.transform, radius, PlateThickness, palette.PlateBuggy);
            var armHeight = LeverHeight;
            if (palette.LeverMesh != null)
            {
                // The model is the base and the post; it is as wide as the disk and keeps its proportions, and the arm sits on its top.
                var bounds = palette.LeverMesh.bounds;
                var scale = radius * 2f / Mathf.Max(bounds.size.x, bounds.size.z);
                disk.transform.localScale = Vector3.one * scale;
                disk.transform.localPosition = new Vector3(0f, bounds.extents.y * scale - bounds.center.y * scale, 0f) ;
                disk.GetComponent<MeshFilter>().sharedMesh = palette.LeverMesh;
                disk.GetComponent<MeshRenderer>().sharedMaterial = palette.LeverMaterial;
                armHeight = bounds.size.y * scale;
            }
            var post = new GameObject("Post");
            post.transform.SetParent(marker.transform, false);
            post.transform.localPosition = Vector3.up * (LeverHeight * 0.5f);
            post.transform.localScale = new Vector3(0.4f, LeverHeight * 0.5f, 0.4f);
            if (palette.LeverMesh == null)
            {
                post.AddComponent<MeshFilter>().sharedMesh = CourseMeshes.Cylinder;
                post.AddComponent<MeshRenderer>().sharedMaterial = palette.Surface(CourseSurface.Metal);
            }

            var pivot = new GameObject("Arm");
            pivot.transform.SetParent(marker.transform, false);
            pivot.transform.localPosition = Vector3.up * armHeight;
            var grip = new GameObject("Grip");
            grip.transform.SetParent(pivot.transform, false);
            grip.transform.localPosition = Vector3.up * (LeverArm * 0.5f);
            grip.transform.localScale = new Vector3(0.25f, LeverArm * 0.5f, 0.25f);
            grip.AddComponent<MeshFilter>().sharedMesh = CourseMeshes.Cylinder;
            grip.AddComponent<MeshRenderer>().sharedMaterial = palette.Surface(CourseSurface.Hazard);
            marker.AddComponent<MechanismLever>().Configure(disk.GetComponent<Renderer>(), pivot.transform);
        }

        /// <summary>A thin frame round where a plank goes, level with its top; nothing drives into it.</summary>
        private static void AddSeat(GameObject marker, Vector3 size, CoursePalette palette)
        {
            var height = size.y + SeatFrame * 0.5f;
            var across = size.x * 0.5f - SeatFrame * 0.5f;
            var along = size.z * 0.5f - SeatFrame * 0.5f;
            var frame = new[]
            {
                SeatEdge(marker.transform, new Vector3(-across, height, 0f), new Vector3(SeatFrame, SeatFrame, size.z), true, palette),
                SeatEdge(marker.transform, new Vector3(across, height, 0f), new Vector3(SeatFrame, SeatFrame, size.z), true, palette),
                SeatEdge(marker.transform, new Vector3(0f, height, -along), new Vector3(size.x, SeatFrame, SeatFrame), false, palette),
                SeatEdge(marker.transform, new Vector3(0f, height, along), new Vector3(size.x, SeatFrame, SeatFrame), false, palette),
            };
            marker.AddComponent<PlankSeatView>().Configure(frame);
        }

        /// <summary>One side of the frame. With a rail model its long axis (X) lies along the side, stretched to the side's length.</summary>
        private static Renderer SeatEdge(Transform parent, Vector3 at, Vector3 size, bool alongZ, CoursePalette palette)
        {
            var edge = new GameObject("Edge");
            edge.transform.SetParent(parent, false);
            edge.transform.localPosition = at;
            var renderer = edge.AddComponent<MeshRenderer>();
            var mesh = palette.SeatRailMesh;
            if (mesh == null)
            {
                edge.transform.localScale = size;
                edge.AddComponent<MeshFilter>().sharedMesh = CourseMeshes.Cube;
                renderer.sharedMaterial = palette.Checkpoint;
                return renderer;
            }

            var bounds = mesh.bounds;
            var length = alongZ ? size.z : size.x;
            edge.transform.localRotation = alongZ ? Quaternion.Euler(0f, 90f, 0f) : Quaternion.identity;
            edge.transform.localScale = new Vector3(length / bounds.size.x, SeatFrame / bounds.size.y, SeatFrame / bounds.size.z);
            edge.AddComponent<MeshFilter>().sharedMesh = mesh;
            renderer.sharedMaterial = palette.SeatRailMaterial;
            return renderer;
        }

        private static GameObject AddDisk(Transform parent, float radius, float thickness, Material material)
        {
            var disk = new GameObject("Disk");
            disk.transform.SetParent(parent, false);
            disk.transform.localPosition = Vector3.up * (thickness * 0.5f);
            disk.transform.localScale = new Vector3(radius * 2f, thickness * 0.5f, radius * 2f);
            disk.AddComponent<MeshFilter>().sharedMesh = CourseMeshes.Cylinder;
            disk.AddComponent<MeshRenderer>().sharedMaterial = material;
            return disk;
        }

        private static void AddPole(Transform parent, CoursePalette palette)
        {
            var pole = new GameObject("Pole");
            pole.transform.SetParent(parent, false);
            pole.AddComponent<MeshFilter>();
            var renderer = pole.AddComponent<MeshRenderer>();
            if (palette.FlagMesh == null)
            {
                pole.transform.localPosition = Vector3.up * (PoleHeight * 0.5f);
                pole.transform.localScale = new Vector3(PoleRadius * 2f, PoleHeight * 0.5f, PoleRadius * 2f);
                pole.GetComponent<MeshFilter>().sharedMesh = CourseMeshes.Cylinder;
                renderer.sharedMaterial = palette.Checkpoint;
                return;
            }

            // The model keeps its proportions: as tall as the pole, standing on the marker.
            var bounds = palette.FlagMesh.bounds;
            var scale = PoleHeight / bounds.size.y;
            pole.transform.localScale = Vector3.one * scale;
            pole.transform.localPosition = new Vector3(-bounds.center.x * scale, -bounds.min.y * scale, -bounds.center.z * scale);
            pole.GetComponent<MeshFilter>().sharedMesh = palette.FlagMesh;
            renderer.sharedMaterial = palette.FlagMaterial;
        }
    }
}
