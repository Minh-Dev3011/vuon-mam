using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using static SproutPuzzle.Editor.PlayModeUiDriver;

namespace SproutPuzzle.Editor
{
    internal static class GameplayPlayModeChecks
    {
        internal static IEnumerator Run()
        {
            yield return null;
            var view = UnityEngine.Object.FindFirstObjectByType<GameUiReferences>();
            var audio = view.GetComponent<AudioCuePlayer>();
            var game = view.GetComponent<RoundController>();
            var played = new List<AudioCue>();
            audio.CuePlayed += played.Add;
            try
            {
                PuzzleValidation.Check(audio.MusicSource.clip != null && audio.MusicSource.loop &&
                    Enum.GetValues(typeof(AudioCue)).Cast<AudioCue>().All(cue =>
                        audio.Clip(cue) != null && audio.Clip(cue).length > 0.1f),
                    "Music or an event sound is missing.");
                audio.SetSound(true);
                audio.SetMusic(true);
                GameFrameCapture.SavePreview(view, "Home");
                var buttonPointer = PointerAt(view.Play);
                ExecuteEvents.Execute(view.Play.gameObject, buttonPointer, ExecuteEvents.pointerDownHandler);
                var pressDeadline = Time.unscaledTime + 0.17f;
                while (view.Play.transform.localScale.x >= 0.985f && Time.unscaledTime < pressDeadline)
                    yield return null;
                PuzzleValidation.Check(view.Play.transform.localScale.x < 0.985f, "Button did not animate on press.");
                ExecuteEvents.Execute(view.Play.gameObject, buttonPointer, ExecuteEvents.pointerUpHandler);
                Click(view.HomeSettings);
                yield return null;
                PuzzleValidation.Check(game.IsBusy && view.SettingsPanel.localScale.x < 1,
                    "Opening settings should animate before controls unlock.");
                while (game.IsBusy) yield return null;
                PuzzleValidation.Check(view.SettingsOverlay.gameObject.activeSelf && !view.Play.IsInteractable(),
                    "Home settings must block Home input.");
                view.Play.onClick.Invoke();
                PuzzleValidation.Check(!game.IsBusy && view.Home.gameObject.activeSelf,
                    "A play callback must not start a round while Settings is open.");
                GameFrameCapture.SavePreview(view, "Settings");

                var soundEnabled = audio.SoundEnabled;
                var musicEnabled = audio.MusicEnabled;
                Click(view.Sound);
                Click(view.Music);
                PuzzleValidation.Check(audio.SoundEnabled != soundEnabled && audio.MusicEnabled != musicEnabled &&
                    audio.SoundSource.mute == !audio.SoundEnabled && audio.MusicSource.mute == !audio.MusicEnabled,
                    "Settings must update preferences and mute channels independently.");
                PuzzleValidation.Check(view.SoundState.text == "Off" && view.MusicState.text == "Off",
                    "Disabled audio controls must show Off.");
                var numberMuted = played.Count;
                audio.Play(AudioCue.Match);
                PuzzleValidation.Check(played.Count == numberMuted, "Muted effects still emit a cue.");
                Click(view.Sound);
                Click(view.Music);
                PuzzleValidation.Check(view.SoundState.text == "On" && view.MusicState.text == "On",
                    "Enabled audio controls must show On.");
                Click(view.CloseSettings);
                do { yield return null; } while (game.IsBusy);
                Click(view.Play);
                PuzzleValidation.Check(view.Transition.gameObject.activeSelf && game.IsBusy,
                    "Starting a round should animate the screen transition.");
                do { yield return null; } while (game.IsBusy);
                PuzzleValidation.Check(view.Game.gameObject.activeSelf && view.TileLayer.childCount == 24,
                    "Play must open Game with a fresh board.");
                GameFrameCapture.SavePreview(view, "Game");

                Click(view.GameSettings);
                do { yield return null; } while (game.IsBusy);
                var exposedTile = FindTile(view, PuzzleValidation.WinningRoute[0]);
                PuzzleValidation.Check(view.SettingsOverlay.gameObject.activeSelf &&
                    !exposedTile.Button.IsInteractable(), "Game settings must block board input.");
                exposedTile.Button.onClick.Invoke();
                PuzzleValidation.Check(!game.IsBusy && exposedTile.Rect.parent == view.TileLayer,
                    "A tile callback must not change the round while Settings is open.");
                Click(view.CloseSettings);
                do { yield return null; } while (game.IsBusy);
                var blocked = FindTile(view, PuzzleValidation.BlockedTile);
                PuzzleValidation.Check(!blocked.Button.IsInteractable(), "Covered tile is clickable.");

                var sawMatchEffect = false;
                var firstPick = true;
                foreach (var id in PuzzleValidation.WinningRoute)
                {
                    var tile = FindTile(view, id);
                    Click(tile.Button);
                    PuzzleValidation.Check(game.IsBusy && tile.Rect.parent == view.EffectsLayer,
                        "Picked tile must enter the animation layer before landing.");
                    if (firstPick)
                    {
                        var competing = FindTile(view, PuzzleValidation.WinningRoute[1]);
                        competing.Button.onClick.Invoke();
                        view.GameSettings.onClick.Invoke();
                        PuzzleValidation.Check(competing.Rect.parent == view.TileLayer &&
                            !view.SettingsOverlay.gameObject.activeSelf, "Input bypassed the in-flight lock.");
                        firstPick = false;
                    }
                    while (game.IsBusy)
                    {
                        if (!sawMatchEffect && view.EffectsLayer.Find("Harvest Burst") != null)
                        {
                            sawMatchEffect = true;
                            GameFrameCapture.SavePreview(view, "Match");
                        }
                        yield return null;
                    }
                    yield return null;
                }
                PuzzleValidation.Check(sawMatchEffect && !view.Transition.gameObject.activeSelf,
                    "Match needs VFX and must clear the transition after the final move.");
                PuzzleValidation.Check(view.Result.gameObject.activeSelf &&
                    view.ResultTitle.text == "Garden Cleared!" && view.ResultSubtitle.text == "A perfect harvest.",
                    "Winning sequence must show the shared Result screen.");
                GameFrameCapture.SavePreview(view, "Result");
                Click(view.Replay);
                do { yield return null; } while (game.IsBusy);
                PuzzleValidation.Check(view.Game.gameObject.activeSelf && view.TileLayer.childCount == 24 &&
                    view.EffectsLayer.childCount == 0, "Replay must reset the board and tray.");

                foreach (var id in PuzzleValidation.LosingRoute)
                {
                    Click(FindTile(view, id).Button);
                    do { yield return null; } while (game.IsBusy);
                }
                PuzzleValidation.Check(view.Result.gameObject.activeSelf &&
                    view.ResultTitle.text == "Tray Full!" && view.ResultSubtitle.text == "Try matching three of a kind.",
                    "Losing sequence must show the matching Result state.");
                GameFrameCapture.SavePreview(view, "Defeat");
                Click(view.Replay);
                do { yield return null; } while (game.IsBusy);
                PuzzleValidation.Check(view.TileLayer.childCount == 24 && view.EffectsLayer.childCount == 0,
                    "Replaying after defeat must reset the board and tray again.");
                foreach (var id in PuzzleValidation.LosingRoute)
                {
                    Click(FindTile(view, id).Button);
                    do { yield return null; } while (game.IsBusy);
                }
                Click(view.ReturnHome);
                do { yield return null; } while (game.IsBusy);
                PuzzleValidation.Check(view.Home.gameObject.activeSelf && view.EffectsLayer.childCount == 0,
                    "Home must clean up the previous round.");
                Debug.Log("VUONMAM_GATE_3: Play Mode; Settings, channel toggles, win, replay, lose, and Home.");
                Debug.Log("VUONMAM_GATE_5: button press, popup and screen motion, tile flight, match particles, end transition.");
                PuzzleValidation.Check(Enum.GetValues(typeof(AudioCue)).Cast<AudioCue>().All(played.Contains) &&
                    played.Count(cue => cue == AudioCue.Pick) == 38 &&
                    played.Count(cue => cue == AudioCue.Match) == 8 &&
                    played.Count(cue => cue == AudioCue.Win) == 1 &&
                    played.Count(cue => cue == AudioCue.Lose) == 2,
                    "Audio event counts did not follow accepted moves and outcomes.");
                Debug.Log("VUONMAM_GATE_6: seven audio cues, mute behavior, rapid input lock, two replays.");
            }
            finally
            {
                audio.CuePlayed -= played.Add;
            }
        }
    }
}
