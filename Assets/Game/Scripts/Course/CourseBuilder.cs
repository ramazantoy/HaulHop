using AF.Core;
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
        private const float ModelPlateThickness = 0.08f;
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
                case MarkerKind.PlateTruck: AddPlate(go, data, palette.PlateTruck, palette); break;
                case MarkerKind.PlateBuggy: AddPlate(go, data, palette.PlateBuggy, palette); break;
                case MarkerKind.Gate when data.Link != CourseMarkerData.NoLink: AddGate(go, data.Size, palette); break;
                case MarkerKind.CheckpointTruck:
                case MarkerKind.CheckpointBuggy:
                case MarkerKind.MidpointTruck:
                case MarkerKind.MidpointBuggy:
                    AddDisk(go.transform, data.Radius, DiskThickness, palette.Checkpoint);
                    AddPole(go.transform, palette.Checkpoint);
                    break;
            }
        }

        /// <summary>A plate is a disk; one that works something also gets the part that shows whether it does.</summary>
        private static void AddPlate(GameObject marker, CourseMarkerData data, Material material, CoursePalette palette)
        {
            var disk = AddDisk(marker.transform, data.Radius, PlateThickness, material);
            if (palette.PlateMesh != null && data.Link != CourseMarkerData.NoLink) DressPlate(disk, data.Radius, palette);
            if (data.Link != CourseMarkerData.NoLink) marker.AddComponent<MechanismPlate>().Configure(disk.GetComponent<Renderer>());
        }

        /// <summary>The leaf of a gate that opens: a solid kinematic box standing in the gate, lifted by its <see cref="MechanismDoor"/>.</summary>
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
            marker.AddComponent<MechanismDoor>().Configure(body, size);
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

        private static void AddPole(Transform parent, Material material)
        {
            var pole = new GameObject("Pole");
            pole.transform.SetParent(parent, false);
            pole.transform.localPosition = Vector3.up * (PoleHeight * 0.5f);
            pole.transform.localScale = new Vector3(PoleRadius * 2f, PoleHeight * 0.5f, PoleRadius * 2f);
            pole.AddComponent<MeshFilter>().sharedMesh = CourseMeshes.Cylinder;
            pole.AddComponent<MeshRenderer>().sharedMaterial = material;
        }
    }
}
