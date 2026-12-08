using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace VuonMam
{
    [RequireComponent(typeof(GardenView))]
    public sealed class GardenGame : MonoBehaviour
    {
        [SerializeField] private GardenLevel level;
        [SerializeField] private GardenTileView tilePrefab;
        [SerializeField] private GardenArt art;

        private readonly Dictionary<int, GardenTileView> tileViews = new();
        private GardenView view;
        private GardenAudio audio;
        private GardenEffects effects;
        private RectTransform activeScreen;
        private GardenRound round;
        private bool busy;

        public bool IsBusy => busy;

        private void Awake()
        {
            view = GetComponent<GardenView>();
            audio = GetComponent<GardenAudio>();
            effects = GetComponent<GardenEffects>();
            activeScreen = view.Home;
            view.Play.onClick.AddListener(BeginRound);
            view.Replay.onClick.AddListener(BeginRound);
            view.ReturnHome.onClick.AddListener(ShowHome);
            view.HomeSettings.onClick.AddListener(OpenSettings);
            view.GameSettings.onClick.AddListener(OpenSettings);
            view.CloseSettings.onClick.AddListener(CloseSettings);
            view.Sound.onClick.AddListener(ToggleSound);
            view.Music.onClick.AddListener(ToggleMusic);
            RefreshSettings();
        }

        private void BeginRound()
        {
            if (!busy)
            {
                audio.Play(GardenCue.Button);
                StartCoroutine(TransitionTo(view.Game, PopulateRound));
            }
        }

        private void PopulateRound()
        {
            ClearTiles();
            var layout = level.Layout();
            round = new GardenRound(layout);
            foreach (var tile in layout)
            {
                var instance = Instantiate(tilePrefab, view.TileLayer);
                instance.Rect.anchoredPosition = tile.Position;
                instance.Bind(tile, art.Crop(tile.Kind), Select);
                tileViews.Add(tile.Id, instance);
            }
            RefreshBoard();
        }

        private void Select(int id)
        {
            if (busy || round == null || activeScreen != view.Game || view.SettingsOverlay.gameObject.activeSelf ||
                !round.TryPick(id, out var move))
                return;

            StartCoroutine(AnimateMove(id, move));
        }

        private IEnumerator AnimateMove(int id, GardenMove move)
        {
            busy = true;
            audio.Play(GardenCue.Pick);
            var selected = tileViews[id];
            selected.Rect.SetParent(view.EffectsLayer, true);
            selected.EnterTray();
            var startingSize = selected.Rect.sizeDelta;
            var traySize = new Vector2(57, 60);
            RefreshBoard();
            yield return GardenMotion.Tween(0.075f, t =>
                selected.Rect.localScale = Vector3.one * Mathf.Lerp(1, 1.12f, GardenMotion.EaseOut(t)));

            yield return MoveTray(move.BeforeMatch, 0.205f, id, (progress, rect) =>
            {
                rect.sizeDelta = Vector2.Lerp(startingSize, traySize, GardenMotion.EaseOut(progress));
                rect.localScale = Vector3.one * (1 + 0.12f * (1 - progress));
                rect.localEulerAngles = new Vector3(0, 0, 12 * Mathf.Sin(progress * Mathf.PI));
            });

            if (move.Matched.Length > 0)
            {
                audio.Play(GardenCue.Match);
                var middle = tileViews[move.Matched[1]].Rect.anchoredPosition;
                effects.Burst(view.EffectsLayer, art.RoundedSurface, middle, 18, 146);
                yield return GardenMotion.Tween(0.23f, progress =>
                {
                    var scale = progress < 0.34f
                        ? Mathf.Lerp(1, 1.14f, progress / 0.34f)
                        : Mathf.Lerp(1.14f, 0.06f, GardenMotion.EaseOut(Mathf.InverseLerp(0.34f, 1, progress)));
                    foreach (var matched in move.Matched)
                        tileViews[matched].Rect.localScale = Vector3.one * scale;
                });
                foreach (var matched in move.Matched)
                {
                    Destroy(tileViews[matched].gameObject);
                    tileViews.Remove(matched);
                }
                yield return MoveTray(round.Tray, 0.135f);
            }

            if (round.Outcome != RoundOutcome.Playing)
            {
                yield return new WaitForSecondsRealtime(0.2f);
                yield return TransitionTo(view.Result, () => PrepareResult(round.Outcome));
            }
            busy = false;
        }

        private IEnumerator MoveTray(IReadOnlyList<int> ids, float duration, int flying = -1,
            Action<float, RectTransform> animateFlight = null)
        {
            var starts = new Vector2[ids.Count];
            var targets = new Vector2[ids.Count];
            var rects = new RectTransform[ids.Count];
            for (var i = 0; i < ids.Count; i++)
            {
                rects[i] = tileViews[ids[i]].Rect;
                starts[i] = rects[i].anchoredPosition;
                targets[i] = view.EffectsLayer.InverseTransformPoint(view.Slots[i].position);
            }
            yield return GardenMotion.Tween(duration, progress =>
            {
                for (var i = 0; i < ids.Count; i++)
                {
                    var position = Vector2.Lerp(starts[i], targets[i], GardenMotion.Smooth(progress));
                    if (ids[i] == flying)
                    {
                        position += new Vector2(39 * Mathf.Sin(progress * Mathf.PI), 21 * Mathf.Sin(progress * Mathf.PI));
                        animateFlight?.Invoke(progress, rects[i]);
                    }
                    rects[i].anchoredPosition = position;
                }
            });
        }

        private void RefreshBoard()
        {
            foreach (var entry in tileViews)
                if (round.IsOnBoard(entry.Key))
                    entry.Value.ShowBlocked(round.IsBlocked(entry.Key));
            view.Remaining.text = $"{round.Remaining} ô trong vườn";
        }

        private void PrepareResult(RoundOutcome outcome)
        {
            var won = outcome == RoundOutcome.Won;
            view.ResultTitle.text = won ? "Vườn đã sạch!" : "Khay đầy rồi!";
            view.ResultSubtitle.text = won ? "Một vụ thu hoạch trọn vẹn" : "Thử gom theo từng bộ ba nhé";
            view.ResultArt.sprite = won ? art.Illustration : art.Crop(TileKind.Pumpkin);
            audio.Play(won ? GardenCue.Win : GardenCue.Lose);
            if (won)
                effects.Burst(view.Result, art.RoundedSurface, new Vector2(0, -56), 24, 229);
        }

        private void ShowHome()
        {
            if (!busy)
            {
                audio.Play(GardenCue.Button);
                StartCoroutine(TransitionTo(view.Home, () =>
                {
                    ClearTiles();
                    round = null;
                }));
            }
        }

        private void ClearTiles()
        {
            foreach (var instance in tileViews.Values)
                Destroy(instance.gameObject);
            tileViews.Clear();
        }

        private IEnumerator TransitionTo(RectTransform screen, Action prepare)
        {
            busy = true;
            activeScreen.GetComponent<CanvasGroup>().interactable = false;
            var curtain = view.Transition;
            curtain.gameObject.SetActive(true);
            yield return GardenMotion.Tween(0.17f, t =>
                curtain.anchoredPosition = Vector2.right * Mathf.Lerp(-545, 0, GardenMotion.Smooth(t)));
            activeScreen.GetComponent<CanvasGroup>().interactable = true;
            prepare?.Invoke();
            activeScreen = screen;
            EventSystem.current.SetSelectedGameObject(null);
            view.Home.gameObject.SetActive(view.Home == screen);
            view.Game.gameObject.SetActive(view.Game == screen);
            view.Result.gameObject.SetActive(view.Result == screen);
            screen.GetComponent<CanvasGroup>().interactable = false;
            yield return GardenMotion.Tween(0.22f, t =>
                curtain.anchoredPosition = Vector2.right * Mathf.Lerp(0, 545, GardenMotion.EaseOut(t)));
            curtain.gameObject.SetActive(false);
            screen.GetComponent<CanvasGroup>().interactable = true;
            busy = false;
        }

        private void OpenSettings()
        {
            if (!busy)
            {
                RefreshSettings();
                audio.Play(GardenCue.PopupOpen);
                StartCoroutine(AnimateSettings(true));
            }
        }

        private void CloseSettings()
        {
            if (!busy)
            {
                audio.Play(GardenCue.PopupClose);
                StartCoroutine(AnimateSettings(false));
            }
        }

        private IEnumerator AnimateSettings(bool opening)
        {
            busy = true;
            var settings = view.SettingsOverlay.GetComponent<CanvasGroup>();
            activeScreen.GetComponent<CanvasGroup>().interactable = false;
            settings.interactable = false;
            view.SettingsOverlay.gameObject.SetActive(true);
            yield return GardenMotion.Tween(opening ? 0.21f : 0.15f, t =>
            {
                var progress = opening ? GardenMotion.EaseOut(t) : 1 - GardenMotion.Smooth(t);
                settings.alpha = progress;
                view.SettingsPanel.localScale = Vector3.one * Mathf.Lerp(0.84f, 1, progress);
                view.SettingsPanel.anchoredPosition = Vector2.down * Mathf.Lerp(22, 0, progress);
            });
            if (opening)
            {
                settings.interactable = true;
                view.CloseSettings.Select();
            }
            else
            {
                view.SettingsOverlay.gameObject.SetActive(false);
                activeScreen.GetComponent<CanvasGroup>().interactable = true;
                EventSystem.current.SetSelectedGameObject(null);
            }
            busy = false;
        }

        private void ToggleSound()
        {
            audio.SetSound(!audio.SoundEnabled);
            audio.Play(GardenCue.Button);
            RefreshSettings();
        }

        private void ToggleMusic()
        {
            audio.SetMusic(!audio.MusicEnabled);
            audio.Play(GardenCue.Button);
            RefreshSettings();
        }

        private void RefreshSettings()
        {
            view.SoundState.text = audio.SoundEnabled ? "Bật" : "Tắt";
            view.MusicState.text = audio.MusicEnabled ? "Bật" : "Tắt";
        }
    }
}
