using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace VuonMam.Editor
{
    internal static class GardenClipCapture
    {
        private const int FramesPerSecond = 24;

        public static IEnumerator Record()
        {
            var args = Environment.GetCommandLineArgs();
            var option = Array.IndexOf(args, "-gardenClip");
            if (option < 0 || option + 1 >= args.Length)
                throw new ArgumentException("Provide an output directory with -gardenClip.");
            var output = args[option + 1];
            Directory.CreateDirectory(output);

            yield return null;
            var view = UnityEngine.Object.FindFirstObjectByType<GardenView>();
            var game = view.GetComponent<GardenGame>();
            var audio = view.GetComponent<GardenAudio>();
            var oldSound = PlayerPrefs.GetInt(GardenAudio.SoundPreference, -1);
            var oldMusic = PlayerPrefs.GetInt(GardenAudio.MusicPreference, -1);
            var target = new RenderTexture(540, 960, 24, RenderTextureFormat.ARGB32);
            var pixels = new Texture2D(540, 960, TextureFormat.RGB24, false);
            var actions = new Queue<Func<Button>>();
            actions.Enqueue(() => view.HomeSettings);
            actions.Enqueue(() => view.CloseSettings);
            actions.Enqueue(() => view.Play);
            foreach (var cell in GardenChecks.WinningRoute.Split(' '))
            {
                var id = GardenChecks.TileId(cell);
                actions.Enqueue(() => GardenPlayCheck.FindTile(view, id).Button);
            }

            var pointer = new GameObject("Recording Tap", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            pointer.transform.SetParent(view.Frame, false);
            pointer.rectTransform.sizeDelta = Vector2.one * 34;
            pointer.sprite = view.Play.image.sprite;
            pointer.raycastTarget = false;
            pointer.enabled = false;

            using var timeline = new StreamWriter(Path.Combine(output, "audio.tsv"));
            var start = Time.realtimeSinceStartupAsDouble;
            timeline.WriteLine(FormattableString.Invariant($"0	GardenTheme	{audio.MusicSource.volume}"));
            void OnCue(GardenCue cue) =>
                timeline.WriteLine(FormattableString.Invariant(
                    $"{Time.realtimeSinceStartupAsDouble - start:F4}	{cue}	{audio.SoundSource.volume}"));
            var frame = -1;
            byte[] previousFrame = null;
            var nextAction = 1.1;
            var tapTime = -1.0;
            var resultSince = -1.0;

            try
            {
                audio.SetSound(true);
                audio.SetMusic(true);
                audio.MusicSource.Stop();
                audio.MusicSource.Play();
                audio.CuePlayed += OnCue;
                while (true)
                {
                    var time = Time.realtimeSinceStartupAsDouble - start;
                    if (!game.IsBusy && time >= nextAction && actions.Count > 0)
                    {
                        var button = actions.Dequeue()();
                        pointer.rectTransform.position = button.transform.position;
                        tapTime = time;
                        GardenPlayCheck.Click(button);
                        var delay = actions.Count == 26 ? 1.15 : actions.Count >= 24 ? 0.52 : 0.12;
                        nextAction = time + delay;
                    }

                    var tapProgress = (float)((time - tapTime) / 0.29);
                    pointer.enabled = tapProgress >= 0 && tapProgress < 1;
                    if (pointer.enabled)
                    {
                        pointer.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.7f, 1.55f, tapProgress);
                        pointer.color = new Color(1f, 0.79f, 0.29f, (1 - tapProgress) * 0.77f);
                    }

                    var due = (int)(time * FramesPerSecond);
                    if (due > frame)
                    {
                        var rendered = GardenScreenCapture.Render(view, target, pixels, jpeg: true);
                        while (++frame <= due)
                        {
                            var path = Path.Combine(output, $"frame-{frame:00000}.jpg");
                            File.WriteAllBytes(path, frame == due ? rendered : previousFrame ?? rendered);
                        }
                        frame = due;
                        previousFrame = rendered;
                    }

                    if (actions.Count == 0 && !game.IsBusy && resultSince < 0)
                    {
                        GardenSceneBuilder.Check(view.Result.gameObject.activeSelf &&
                            view.ResultTitle.text == "Vườn đã sạch!", "The recording must end in a win.");
                        resultSince = time;
                    }
                    if (resultSince >= 0 && time - resultSince > 2)
                        break;
                    if (time > 65)
                        throw new TimeoutException("The recording did not reach Result.");
                    yield return null;
                }
                Debug.Log(string.Format(CultureInfo.InvariantCulture,
                    "VUONMAM_GATE_7: captured {0} frames at {1} fps; Home, Settings, Game, Win.", frame + 1,
                    FramesPerSecond));
            }
            finally
            {
                audio.CuePlayed -= OnCue;
                RestorePreference(GardenAudio.SoundPreference, oldSound);
                RestorePreference(GardenAudio.MusicPreference, oldMusic);
                PlayerPrefs.Save();
                target.Release();
                UnityEngine.Object.Destroy(target);
                UnityEngine.Object.Destroy(pixels);
                UnityEngine.Object.Destroy(pointer.gameObject);
            }
        }

        private static void RestorePreference(string key, int value)
        {
            if (value < 0)
                PlayerPrefs.DeleteKey(key);
            else
                PlayerPrefs.SetInt(key, value);
        }
    }
}
