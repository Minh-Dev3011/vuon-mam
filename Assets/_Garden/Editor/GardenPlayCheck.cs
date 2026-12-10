using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace VuonMam.Editor
{
    [InitializeOnLoad]
    public static class GardenPlayCheck
    {
        private const string Pending = "VuonMam.PlayCheck";
        private const string Recording = "VuonMam.Recording";
        private static IEnumerator routine;

        static GardenPlayCheck()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        public static void Run()
        {
            GardenChecks.BuildAndCheckGameplay();
            GardenArtBuilder.Verify();
            SessionState.SetBool(Pending, true);
            EditorApplication.delayCall += EditorApplication.EnterPlaymode;
        }

        public static void RunExisting()
        {
            EditorSceneManager.OpenScene(GardenSceneBuilder.ScenePath);
            GardenChecks.VerifyScene();
            GardenChecks.VerifyGameplay();
            GardenArtBuilder.Verify();
            SessionState.SetBool(Pending, true);
            EditorApplication.delayCall += EditorApplication.EnterPlaymode;
        }

        public static void Record()
        {
            SessionState.SetBool(Recording, true);
            RunExisting();
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Pending, false))
                return;
            routine = SessionState.GetBool(Recording, false) ? GardenClipCapture.Record() : Verify();
            EditorApplication.update += Tick;
        }

        private static void Tick()
        {
            try
            {
                if (routine.MoveNext())
                    return;
                Finish(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Finish(1);
            }
        }

        private static void Finish(int exitCode)
        {
            EditorApplication.update -= Tick;
            SessionState.EraseBool(Pending);
            SessionState.EraseBool(Recording);
            (routine as IDisposable)?.Dispose();
            EditorApplication.Exit(exitCode);
        }

        private static IEnumerator Verify()
        {
            yield return null;
            var view = UnityEngine.Object.FindFirstObjectByType<GardenView>();
            var audio = view.GetComponent<GardenAudio>();
            var game = view.GetComponent<GardenGame>();
            var previousSound = PlayerPrefs.GetInt(GardenAudio.SoundPreference, -1);
            var previousMusic = PlayerPrefs.GetInt(GardenAudio.MusicPreference, -1);
            var played = new List<GardenCue>();
            audio.CuePlayed += played.Add;
            try
            {
                GardenChecks.Check(audio.MusicSource.clip != null && audio.MusicSource.loop &&
                    Enum.GetValues(typeof(GardenCue)).Cast<GardenCue>().All(cue =>
                        audio.Clip(cue) != null && audio.Clip(cue).length > 0.1f),
                    "Music or an event sound is missing.");
                audio.SetSound(true);
                audio.SetMusic(true);
                GardenScreenCapture.SavePreview(view, "Home");
                var buttonPointer = PointerAt(view.Play);
                ExecuteEvents.Execute(view.Play.gameObject, buttonPointer, ExecuteEvents.pointerDownHandler);
                var pressDeadline = Time.unscaledTime + 0.17f;
                while (view.Play.transform.localScale.x >= 0.985f && Time.unscaledTime < pressDeadline)
                    yield return null;
                GardenChecks.Check(view.Play.transform.localScale.x < 0.985f, "Button did not animate on press.");
                ExecuteEvents.Execute(view.Play.gameObject, buttonPointer, ExecuteEvents.pointerUpHandler);
                Click(view.HomeSettings);
                yield return null;
                GardenChecks.Check(game.IsBusy && view.SettingsPanel.localScale.x < 1,
                    "Opening settings should animate before controls unlock.");
                while (game.IsBusy) yield return null;
                GardenChecks.Check(view.SettingsOverlay.gameObject.activeSelf && !view.Play.IsInteractable(),
                    "Home settings must block Home input.");
                view.Play.onClick.Invoke();
                GardenChecks.Check(!game.IsBusy && view.Home.gameObject.activeSelf,
                    "A play callback must not start a round while Settings is open.");
                GardenScreenCapture.SavePreview(view, "Settings");

                var soundEnabled = audio.SoundEnabled;
                var musicEnabled = audio.MusicEnabled;
                Click(view.Sound);
                Click(view.Music);
                GardenChecks.Check(audio.SoundEnabled != soundEnabled && audio.MusicEnabled != musicEnabled &&
                    audio.SoundSource.mute == !audio.SoundEnabled && audio.MusicSource.mute == !audio.MusicEnabled,
                    "Settings must update preferences and mute channels independently.");
                GardenChecks.Check(view.SoundState.text == "Off" && view.MusicState.text == "Off",
                    "Disabled audio controls must show Off.");
                var numberMuted = played.Count;
                audio.Play(GardenCue.Match);
                GardenChecks.Check(played.Count == numberMuted, "Muted effects still emit a cue.");
                Click(view.Sound);
                Click(view.Music);
                GardenChecks.Check(view.SoundState.text == "On" && view.MusicState.text == "On",
                    "Enabled audio controls must show On.");
                Click(view.CloseSettings);
                do { yield return null; } while (game.IsBusy);
                Click(view.Play);
                GardenChecks.Check(view.Transition.gameObject.activeSelf && game.IsBusy,
                    "Starting a round should animate the screen transition.");
                do { yield return null; } while (game.IsBusy);
                GardenChecks.Check(view.Game.gameObject.activeSelf && view.TileLayer.childCount == 24,
                    "Play must open Game with a fresh board.");
                GardenScreenCapture.SavePreview(view, "Game");

                Click(view.GameSettings);
                do { yield return null; } while (game.IsBusy);
                var exposedTile = FindTile(view, GardenChecks.WinningRoute[0]);
                GardenChecks.Check(view.SettingsOverlay.gameObject.activeSelf &&
                    !exposedTile.Button.IsInteractable(), "Game settings must block board input.");
                exposedTile.Button.onClick.Invoke();
                GardenChecks.Check(!game.IsBusy && exposedTile.Rect.parent == view.TileLayer,
                    "A tile callback must not change the round while Settings is open.");
                Click(view.CloseSettings);
                do { yield return null; } while (game.IsBusy);
                var blocked = FindTile(view, GardenChecks.BlockedTile);
                GardenChecks.Check(!blocked.Button.IsInteractable(), "Covered tile is clickable.");

                var sawMatchEffect = false;
                var firstPick = true;
                foreach (var id in GardenChecks.WinningRoute)
                {
                    var tile = FindTile(view, id);
                    Click(tile.Button);
                    GardenChecks.Check(game.IsBusy && tile.Rect.parent == view.EffectsLayer,
                        "Picked tile must enter the animation layer before landing.");
                    if (firstPick)
                    {
                        var competing = FindTile(view, GardenChecks.WinningRoute[1]);
                        competing.Button.onClick.Invoke();
                        view.GameSettings.onClick.Invoke();
                        GardenChecks.Check(competing.Rect.parent == view.TileLayer &&
                            !view.SettingsOverlay.gameObject.activeSelf, "Input bypassed the in-flight lock.");
                        firstPick = false;
                    }
                    while (game.IsBusy)
                    {
                        if (!sawMatchEffect && view.EffectsLayer.Find("Harvest Burst") != null)
                        {
                            sawMatchEffect = true;
                            GardenScreenCapture.SavePreview(view, "Match");
                        }
                        yield return null;
                    }
                    yield return null;
                }
                GardenChecks.Check(sawMatchEffect && !view.Transition.gameObject.activeSelf,
                    "Match needs VFX and must clear the transition after the final move.");
                GardenChecks.Check(view.Result.gameObject.activeSelf &&
                    view.ResultTitle.text == "Garden Cleared!" && view.ResultSubtitle.text == "A perfect harvest.",
                    "Winning sequence must show the shared Result screen.");
                GardenScreenCapture.SavePreview(view, "Result");
                Click(view.Replay);
                do { yield return null; } while (game.IsBusy);
                GardenChecks.Check(view.Game.gameObject.activeSelf && view.TileLayer.childCount == 24 &&
                    view.EffectsLayer.childCount == 0, "Replay must reset the board and tray.");

                foreach (var id in GardenChecks.LosingRoute)
                {
                    Click(FindTile(view, id).Button);
                    do { yield return null; } while (game.IsBusy);
                }
                GardenChecks.Check(view.Result.gameObject.activeSelf &&
                    view.ResultTitle.text == "Tray Full!" && view.ResultSubtitle.text == "Try matching three of a kind.",
                    "Losing sequence must show the matching Result state.");
                GardenScreenCapture.SavePreview(view, "Defeat");
                Click(view.Replay);
                do { yield return null; } while (game.IsBusy);
                GardenChecks.Check(view.TileLayer.childCount == 24 && view.EffectsLayer.childCount == 0,
                    "Replaying after defeat must reset the board and tray again.");
                foreach (var id in GardenChecks.LosingRoute)
                {
                    Click(FindTile(view, id).Button);
                    do { yield return null; } while (game.IsBusy);
                }
                Click(view.ReturnHome);
                do { yield return null; } while (game.IsBusy);
                GardenChecks.Check(view.Home.gameObject.activeSelf && view.EffectsLayer.childCount == 0,
                    "Home must clean up the previous round.");
                Debug.Log("VUONMAM_GATE_3: Play Mode; Settings, channel toggles, win, replay, lose, and Home.");
                Debug.Log("VUONMAM_GATE_5: button press, popup and screen motion, tile flight, match particles, end transition.");
                GardenChecks.Check(Enum.GetValues(typeof(GardenCue)).Cast<GardenCue>().All(played.Contains) &&
                    played.Count(cue => cue == GardenCue.Pick) == 38 &&
                    played.Count(cue => cue == GardenCue.Match) == 8 &&
                    played.Count(cue => cue == GardenCue.Win) == 1 &&
                    played.Count(cue => cue == GardenCue.Lose) == 2,
                    "Audio event counts did not follow accepted moves and outcomes.");
                Debug.Log("VUONMAM_GATE_6: seven audio cues, mute behavior, rapid input lock, two replays.");
            }
            finally
            {
                Restore(GardenAudio.SoundPreference, previousSound);
                Restore(GardenAudio.MusicPreference, previousMusic);
                PlayerPrefs.Save();
            }
        }

        private static void Restore(string key, int value)
        {
            if (value == -1)
                PlayerPrefs.DeleteKey(key);
            else
                PlayerPrefs.SetInt(key, value);
        }

        internal static void Click(Button button)
        {
            GardenChecks.Check(button.IsInteractable(), $"Cannot click {button.name}.");
            var system = EventSystem.current;
            var pointer = PointerAt(button);
            var hits = new List<RaycastResult>();
            system.RaycastAll(pointer, hits);
            GardenChecks.Check(hits.Count > 0 &&
                ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject) == button.gameObject,
                $"Raycast at {button.name} hit {(hits.Count > 0 ? hits[0].gameObject.name : "nothing")}.");
            ExecuteEvents.Execute(button.gameObject, pointer, ExecuteEvents.pointerClickHandler);
        }

        private static PointerEventData PointerAt(Button button)
        {
            Canvas.ForceUpdateCanvases();
            return new PointerEventData(EventSystem.current)
            {
                position = RectTransformUtility.WorldToScreenPoint(null, button.transform.position),
                button = PointerEventData.InputButton.Left
            };
        }

        internal static GardenTileView FindTile(GardenView view, int id)
        {
            var prefix = $"Tile {id:00} ";
            foreach (Transform child in view.TileLayer)
                if (child.name.StartsWith(prefix, StringComparison.Ordinal))
                    return child.GetComponent<GardenTileView>();
            throw new InvalidOperationException($"Tile {id} was not found on the board.");
        }
    }
}
