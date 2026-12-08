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
            if (current != null && current.Crops.Length == 8 && current.Crops.All(sprite => sprite != null) &&
                current.Illustration != null && current.RoundedSurface != null)
                return current;

            var illustration = SpriteImporter($"{ArtFolder}/Garden-Illustration.png", SpriteImportMode.Single);
            illustration.SaveAndReimport();
            var rounded = BuildRoundedSurface();
            var crops = SliceCrops();
            var art = current == null ? ScriptableObject.CreateInstance<GardenArt>() : current;
            art.Illustration = AssetDatabase.LoadAssetAtPath<Sprite>(illustration.assetPath);
            art.RoundedSurface = rounded;
            art.Crops = crops;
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
                art.Crops.All(sprite => sprite.rect.width > 350 && sprite.rect.height > 350),
                "Each crop needs its own correctly sliced sprite.");
            GardenSceneBuilder.Check(art.Illustration.rect.width > 1000 &&
                art.RoundedSurface.border.x > 0, "Illustration or rounded surface was not imported correctly.");
            foreach (var file in new[] { "Fraunces.ttf", "BeVietnamPro-Medium.ttf" })
            {
                var font = AssetDatabase.LoadAssetAtPath<Font>($"{ArtFolder}/Fonts/{file}");
                GardenSceneBuilder.Check(font != null && "Vườn Mầm Cài đặt Hiệu ứng Chơi lại"
                    .All(character => character == ' ' || font.HasCharacter(character)), $"Missing Vietnamese glyph in {file}.");
            }
            Debug.Log("VUONMAM_GATE_4: eight named crop sprites, large illustration, sliced surfaces, Vietnamese glyphs.");
        }

        private static Sprite[] SliceCrops()
        {
            const string path = ArtFolder + "/Harvest-Crops.png";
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
