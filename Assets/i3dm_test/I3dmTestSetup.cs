using System.Linq;
using UnityEditor;
using UnityEngine;

namespace CesiumForUnity
{
    /// <summary>
    /// i3dm GPU instancing test using Cesium's official TilesetWithTreeBillboards sample.
    /// Verifies that EXT_mesh_gpu_instancing renders each instance at its correct position.
    /// </summary>
    public static class I3dmTestSetup
    {
        private static readonly string TilesetUrl =
            "file://" + Application.dataPath + "/i3dm_samples/tree_tileset.json";

        private const string MenuRoot = "Cesium i3dm Test/";

        [MenuItem(MenuRoot + "Load Tree i3dm (25 instances)")]
        public static void LoadTreeI3dm()
        {
            // Clean up previous test objects
            foreach (var name in new[] { "TreeTileset" })
            {
                var old = GameObject.Find(name);
                if (old != null) Object.DestroyImmediate(old);
            }

            var oldGeoref = Object.FindObjectOfType<CesiumGeoreference>();
            if (oldGeoref != null) Object.DestroyImmediate(oldGeoref.gameObject);

            // Align georeference to the data's location (Philadelphia)
            var georefGo = new GameObject("CesiumGeoreference");
            var georef = georefGo.AddComponent<CesiumGeoreference>();
            georef.longitude = -75.62;
            georef.latitude = 40.04;

            var tilesetGo = new GameObject("TreeTileset");
            tilesetGo.transform.SetParent(georefGo.transform, false);
            var tileset = tilesetGo.AddComponent<Cesium3DTileset>();
            tileset.url = TilesetUrl;
            tileset.tilesetSource = CesiumDataSource.FromUrl;

            Debug.Log("[i3dm Test] 25 tree instances loading... Wait 5s then 'Verify'.");
        }

        [MenuItem(MenuRoot + "Verify")]
        public static void Verify()
        {
            var tilesetGo = GameObject.Find("TreeTileset");
            if (tilesetGo == null)
            {
                Debug.LogWarning("[i3dm Test] Run 'Load Tree i3dm' first.");
                return;
            }

            var meshes = tilesetGo.GetComponentsInChildren<MeshRenderer>(true);
            if (meshes.Length == 0)
            {
                Debug.LogWarning("[i3dm Test] Tiles still loading. Wait longer and retry.");
                return;
            }

            var positions = meshes.Select(m => m.transform.position).Distinct().ToList();

            Debug.Log("<color=yellow>══════ i3dm GPU Instancing Test ══════</color>");
            Debug.Log($"MeshRenderers: {meshes.Length}, Unique positions: {positions.Count}");

            foreach (var p in positions.Take(5))
                Debug.Log($"  ({p.x:F2}, {p.y:F2}, {p.z:F2})");
            if (positions.Count > 5)
                Debug.Log($"  ... and {positions.Count - 5} more");

            if (positions.Count == 25)
                Debug.Log("<color=green>✅ PASS — All 25 tree instances at unique positions.</color>");
            else if (positions.Count > 1)
                Debug.Log($"<color=yellow>⚠️ {positions.Count} positions (expected 25).</color>");
            else
                Debug.Log("<color=red>❌ FAIL — All instances at same position.</color>");

            Debug.Log("<color=yellow>══════════════════════════════════════════</color>");

            // Frame camera on the trees
            if (SceneView.lastActiveSceneView != null)
            {
                var sv = SceneView.lastActiveSceneView;
                sv.pivot = positions[0];
                sv.size = 50f;
                sv.Repaint();
            }
        }
    }
}
