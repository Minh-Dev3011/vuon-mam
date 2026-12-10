using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace SproutPuzzle.Editor
{
    internal static class GameFrameCapture
    {
        public static byte[] Render(GameUiReferences view, RenderTexture target, Texture2D pixels, bool jpeg = false)
        {
            var camera = Camera.main;
            var canvas = view.GetComponent<Canvas>();
            var oldTarget = camera.targetTexture;
            var oldMode = canvas.renderMode;
            var oldCamera = canvas.worldCamera;
            var oldPlane = canvas.planeDistance;
            var oldScale = canvas.scaleFactor;
            var oldActive = RenderTexture.active;
            try
            {
                camera.targetTexture = target;
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 1;
                canvas.scaleFactor = target.width / 540f;
                Canvas.ForceUpdateCanvases();
                var request = new RenderPipeline.StandardRequest { destination = target };
                if (!RenderPipeline.SupportsRenderRequest(camera, request))
                    throw new InvalidOperationException("URP did not support a portrait render request.");
                RenderPipeline.SubmitRenderRequest(camera, request);
                RenderTexture.active = target;
                pixels.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0, false);
                return jpeg ? pixels.EncodeToJPG(94) : pixels.EncodeToPNG();
            }
            finally
            {
                RenderTexture.active = oldActive;
                camera.targetTexture = oldTarget;
                canvas.renderMode = oldMode;
                canvas.worldCamera = oldCamera;
                canvas.planeDistance = oldPlane;
                canvas.scaleFactor = oldScale;
                Canvas.ForceUpdateCanvases();
            }
        }

        public static void SavePreview(GameUiReferences view, string name)
        {
            var args = Environment.GetCommandLineArgs();
            var index = Array.IndexOf(args, "-gardenPreviews");
            if (index < 0 || index + 1 >= args.Length)
                return;
            var path = args[index + 1];
            Directory.CreateDirectory(path);
            var target = new RenderTexture(540, 960, 24, RenderTextureFormat.ARGB32);
            var pixels = new Texture2D(540, 960, TextureFormat.RGB24, false);
            try
            {
                File.WriteAllBytes(Path.Combine(path, $"{name}.png"), Render(view, target, pixels));
            }
            finally
            {
                target.Release();
                UnityEngine.Object.Destroy(target);
                UnityEngine.Object.Destroy(pixels);
            }
        }
    }
}
