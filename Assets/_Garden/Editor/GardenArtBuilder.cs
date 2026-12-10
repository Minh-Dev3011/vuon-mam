using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace VuonMam.Editor
{
    public static class GardenArtBuilder
    {
        internal const string ArtFolder = "Assets/_Garden/Art";
        internal const string ArtPath = "Assets/_Garden/Data/GardenArt.asset";

        public static void BuildAndCheck()
        {
            GardenChecks.BuildAndCheckGameplay();
            Verify();
        }

        internal static GardenArt GetOrCreate()
        {
            var current = AssetDatabase.LoadAssetAtPath<GardenArt>(ArtPath);
            if (current != null && current.Crops != null && current.Crops.Length == 8 &&
                current.Crops.All(sprite => sprite != null) &&
                current.Illustration != null && current.RoundedSurface != null && current.RainBackground != null &&
                current.SettingsIcon != null && current.HomeBackground != null && current.HomeWordmark != null)
                return current;

            var art = current == null ? ScriptableObject.CreateInstance<GardenArt>() : current;
            if (art.Illustration == null)
                art.Illustration = ImportSingle($"{ArtFolder}/Garden-Illustration.png");
            if (art.RoundedSurface == null)
                art.RoundedSurface = BuildRoundedSurface();
            if (art.RainBackground == null)
                art.RainBackground = ImportSingle($"{ArtFolder}/Rain-Garden.png");
            if (art.Crops == null || art.Crops.Length != 8 || art.Crops.Any(sprite => sprite == null))
                art.Crops = SliceCrops($"{ArtFolder}/Rain-Crops.png");
            if (art.SettingsIcon == null)
                art.SettingsIcon = BuildSettingsIcon();
            if (art.HomeBackground == null)
                art.HomeBackground = ImportSingle($"{ArtFolder}/Rain-Home.png");
            if (art.HomeWordmark == null)
                art.HomeWordmark = ImportSingle($"{ArtFolder}/Sprout-Garden-Wordmark.png");
            if (current == null)
                AssetDatabase.CreateAsset(art, ArtPath);
            else
                EditorUtility.SetDirty(art);
            AssetDatabase.SaveAssets();
            return art;
        }

        internal static void Verify()
        {
            var art = AssetDatabase.LoadAssetAtPath<GardenArt>(ArtPath);
            var expected = Enum.GetNames(typeof(TileKind));
            GardenSceneBuilder.Check(art.Crops.Select(sprite => sprite.name).SequenceEqual(expected) &&
                art.Crops.All(sprite => sprite.rect.width > 350 && sprite.rect.height > 350 &&
                    AssetDatabase.GetAssetPath(sprite).EndsWith("/Rain-Crops.png", StringComparison.Ordinal)),
                "Each crop needs its own correctly sliced sprite.");
            GardenSceneBuilder.Check(art.Illustration.rect.width > 1000 &&
                art.RoundedSurface.border.x > 0 && art.RainBackground.rect.height > 1500 &&
                art.SettingsIcon != null, "Illustration, gear or rounded surface was not imported correctly.");
            GardenSceneBuilder.Check(art.HomeBackground != null && art.HomeBackground.rect.height > 1500 &&
                art.HomeWordmark != null && art.HomeWordmark.rect.width > 1000 &&
                AssetDatabase.GetAssetPath(art.HomeWordmark) == $"{ArtFolder}/Sprout-Garden-Wordmark.png",
                "Home needs a portrait background and a separate wordmark.");
            foreach (var file in new[] { "Fraunces.ttf", "BeVietnamPro-Medium.ttf" })
            {
                var font = AssetDatabase.LoadAssetAtPath<Font>($"{ArtFolder}/Fonts/{file}");
                GardenSceneBuilder.Check(font != null && "Play Settings Garden Cleared! Tray Full."
                    .All(character => character == ' ' || font.HasCharacter(character)), $"Missing English UI glyph in {file}.");
            }
            Debug.Log("VUONMAM_GATE_4: eight named crop sprites, large illustration, sliced surfaces, English glyphs.");
        }

        private static Sprite ImportSingle(string path)
        {
            SpriteImporter(path, SpriteImportMode.Single).SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static Sprite[] SliceCrops(string path)
        {
            var importer = SpriteImporter(path, SpriteImportMode.Multiple);
            importer.SaveAndReimport();
            importer.GetSourceTextureWidthAndHeight(out var width, out var height);
            var factories = new SpriteDataProviderFactories();
            factories.Init();
            var provider = factories.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();
            var existing = provider.GetSpriteRects().ToDictionary(rect => rect.name, rect => rect.spriteID);
            var names = Enum.GetNames(typeof(TileKind));
            var rectangles = new SpriteRect[names.Length];
            for (var i = 0; i < rectangles.Length; i++)
            {
                var column = i % 4;
                var row = i / 4;
                var x0 = Mathf.RoundToInt(width * column / 4f);
                var x1 = Mathf.RoundToInt(width * (column + 1) / 4f);
                var y0 = row == 0 ? height / 2 : 0;
                var y1 = row == 0 ? height : height / 2;
                rectangles[i] = new SpriteRect
                {
                    name = names[i],
                    rect = new Rect(x0, y0, x1 - x0, y1 - y0),
                    pivot = new Vector2(0.5f, 0.5f),
                    alignment = SpriteAlignment.Center,
                    spriteID = existing.TryGetValue(names[i], out var id) ? id : GUID.Generate()
                };
            }
            provider.SetSpriteRects(rectangles);
            provider.GetDataProvider<ISpriteNameFileIdDataProvider>()
                .SetNameFileIdPairs(rectangles.Select(rect => new SpriteNameFileIdPair(rect.name, rect.spriteID)));
            provider.Apply();
            importer.SaveAndReimport();
            var sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToDictionary(sprite => sprite.name);
            return names.Select(name => sprites[name]).ToArray();
        }

        private static Sprite BuildSettingsIcon()
        {
            const string path = ArtFolder + "/Settings-Gear.png";
            if (!File.Exists(path))
            {
                const int size = 128;
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                var pixels = new Color32[size * size];
                for (var y = 0; y < size; y++)
                    for (var x = 0; x < size; x++)
                    {
                        var point = new Vector2(x - 63.5f, y - 63.5f);
                        var radius = point.magnitude;
                        var tooth = Mathf.Cos(Mathf.Atan2(point.y, point.x) * 8);
                        var rim = Mathf.Lerp(39, 52, Mathf.InverseLerp(0.03f, 0.63f, tooth));
                        var alpha = Mathf.Min(Mathf.Clamp01(rim + 0.5f - radius),
                            Mathf.Clamp01(radius - 17.5f));
                        pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255));
                    }
                texture.SetPixels32(pixels);
                texture.Apply();
                File.WriteAllBytes(path, texture.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            }
            return ImportSingle(path);
        }

        private static Sprite BuildRoundedSurface()
        {
            const string path = ArtFolder + "/Rounded-Surface.png";
            if (!File.Exists(path))
            {
                const int size = 64;
                const float radius = 16;
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                var pixels = new Color32[size * size];
                for (var y = 0; y < size; y++)
                    for (var x = 0; x < size; x++)
                    {
                        var outside = new Vector2(Mathf.Max(Mathf.Abs(x - 31.5f) - (32 - radius), 0),
                            Mathf.Max(Mathf.Abs(y - 31.5f) - (32 - radius), 0));
                        var alpha = (byte)Mathf.RoundToInt(Mathf.Clamp01(radius + 0.25f - outside.magnitude) * 255);
                        pixels[y * size + x] = new Color32(255, 255, 255, alpha);
                    }
                texture.SetPixels32(pixels);
                texture.Apply();
                File.WriteAllBytes(path, texture.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            }
            var importer = SpriteImporter(path, SpriteImportMode.Single);
            importer.spriteBorder = new Vector4(17, 17, 17, 17);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static TextureImporter SpriteImporter(string path, SpriteImportMode mode)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = mode;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = 2048;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            return importer;
        }
    }
}
