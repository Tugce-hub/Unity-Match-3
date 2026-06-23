using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using MatchThree.Core;
using MatchThree.Gameplay;
using MatchThree.UI;

namespace MatchThree.EditorTools
{
    // Sahneyi, taş prefabını ve sprite'ları tek tıkla otomatik kuran yardımcı araç.
    // Elle Inspector'dan sürükle-bırak yapmak yerine README'deki kurulum adımlarını kod üzerinden uyguluyor.
    public static class Match3SceneSetup
    {
        private static readonly (TileType type, Color color)[] TileColors =
        {
            (TileType.Red, new Color(0.90f, 0.20f, 0.20f)),
            (TileType.Blue, new Color(0.20f, 0.45f, 0.95f)),
            (TileType.Green, new Color(0.25f, 0.80f, 0.30f)),
            (TileType.Yellow, new Color(0.95f, 0.85f, 0.15f)),
            (TileType.Purple, new Color(0.60f, 0.20f, 0.80f)),
            (TileType.Orange, new Color(1.00f, 0.55f, 0.00f)),
        };

        [MenuItem("Match3/Setup Scene")]
        public static void Setup()
        {
            Sprite[] sprites = CreateSprites();
            string tilePrefabPath = CreateTilePrefab();

            BuildScene(tilePrefabPath, sprites);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Match-3 sahne kurulumu tamamlandı.");
        }

        private static Sprite[] CreateSprites()
        {
            string folder = "Assets/Resources/Sprites";
            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder("Assets/Resources", "Sprites");

            var sprites = new Sprite[TileColors.Length];
            var paths = new string[TileColors.Length];

            foreach (var (type, color) in TileColors)
            {
                string path = $"{folder}/Tile_{type}.png";
                paths[(int)type] = path;

                Texture2D tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
                Color border = color * 0.6f;
                border.a = 1f;

                for (int y = 0; y < tex.height; y++)
                {
                    for (int x = 0; x < tex.width; x++)
                    {
                        bool isEdge = x < 3 || y < 3 || x >= tex.width - 3 || y >= tex.height - 3;
                        tex.SetPixel(x, y, isEdge ? border : color);
                    }
                }
                tex.Apply();

                File.WriteAllBytes(path, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
            }

            AssetDatabase.Refresh();

            foreach (var (type, color) in TileColors)
            {
                string path = paths[(int)type];

                TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
                if (importer == null)
                {
                    Debug.LogError($"[Match3Setup] Importer bulunamadı: {path}");
                    continue;
                }

                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 64;
                importer.filterMode = FilterMode.Bilinear;
                EditorUtility.SetDirty(importer);
                importer.SaveAndReimport();

                sprites[(int)type] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }

            return sprites;
        }

        private static string CreateTilePrefab()
        {
            string folder = "Assets/Prefabs";
            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder("Assets", "Prefabs");

            AssetDatabase.Refresh();

            string path = $"{folder}/Tile.prefab";

            GameObject go = new GameObject("Tile", typeof(SpriteRenderer), typeof(BoxCollider2D));
            go.GetComponent<BoxCollider2D>().size = Vector2.one;
            go.AddComponent<Tile>();
            go.AddComponent<TileInputHandler>();

            PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            return path;
        }

        private static void BuildScene(string tilePrefabPath, Sprite[] sprites)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            Tile tilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(tilePrefabPath)?.GetComponent<Tile>();

            Camera cam = Camera.main;
            cam.orthographic = true;
            cam.orthographicSize = 5.5f;
            cam.transform.position = new Vector3(3.5f, 3.5f, -10f);
            cam.backgroundColor = new Color(0.08f, 0.08f, 0.12f);

            GameObject gridGO = new GameObject("GridManager");
            GridManager grid = gridGO.AddComponent<GridManager>();
            var gridSO = new SerializedObject(grid);
            gridSO.FindProperty("tilePrefab").objectReferenceValue = tilePrefab;
            var spritesProp = gridSO.FindProperty("tileSprites");
            spritesProp.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++)
                spritesProp.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
            gridSO.ApplyModifiedPropertiesWithoutUndo();

            new GameObject("GameManager").AddComponent<GameManager>();

            if (Object.FindFirstObjectByType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            new GameObject("UIManager").AddComponent<UIManager>();

            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Match3.unity");

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/Match3.unity", true)
            };
        }

    }
}
