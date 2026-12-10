using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace VuonMam
{
    internal sealed class GardenScreens
    {
        private readonly GardenView view;
        private readonly GardenArt art;
        private readonly GardenAudio audio;
        private readonly GardenEffects effects;
        private RectTransform activeScreen;

        public GardenScreens(GardenView view, GardenArt art, GardenAudio audio, GardenEffects effects)
        {
            this.view = view;
            this.art = art;
            this.audio = audio;
            this.effects = effects;
            activeScreen = view.Home;
            view.Sound.onClick.AddListener(ToggleSound);
            view.Music.onClick.AddListener(ToggleMusic);
            RefreshSettings();
        }

        public bool SettingsOpen => view.SettingsOverlay.gameObject.activeSelf;
        public bool CanSelectTile => activeScreen == view.Game && !SettingsOpen;

        public IEnumerator TransitionTo(RectTransform screen, Action prepare)
        {
            var previousGroup = activeScreen.GetComponent<CanvasGroup>();
            previousGroup.interactable = false;
            var curtain = view.Transition;
            curtain.gameObject.SetActive(true);
            yield return GardenMotion.Tween(0.17f, t =>
                curtain.anchoredPosition = Vector2.right * Mathf.Lerp(-545, 0, GardenMotion.Smooth(t)));

            previousGroup.interactable = true;
            prepare();
            activeScreen = screen;
            EventSystem.current.SetSelectedGameObject(null);
            view.Home.gameObject.SetActive(view.Home == screen);
            view.Game.gameObject.SetActive(view.Game == screen);
            view.Result.gameObject.SetActive(view.Result == screen);
            var nextGroup = screen.GetComponent<CanvasGroup>();
            nextGroup.interactable = false;
            yield return GardenMotion.Tween(0.22f, t =>
                curtain.anchoredPosition = Vector2.right * Mathf.Lerp(0, 545, GardenMotion.EaseOut(t)));
            curtain.gameObject.SetActive(false);
            nextGroup.interactable = true;
        }

        public void PrepareResult(RoundOutcome outcome)
        {
            var won = outcome == RoundOutcome.Won;
            view.ResultTitle.text = won ? "Garden Cleared!" : "Tray Full!";
            view.ResultSubtitle.text = won ? "A perfect harvest." : "Try matching three of a kind.";
            view.ResultArt.sprite = won ? art.Illustration : art.Crop(TileKind.Pumpkin);
            audio.Play(won ? GardenCue.Win : GardenCue.Lose);
            if (won)
                effects.Burst(view.Result, art.RoundedSurface, new Vector2(0, -56), 24, 229);
        }

        public IEnumerator AnimateSettings(bool opening)
        {
            if (opening)
                RefreshSettings();
            var settings = view.SettingsOverlay.GetComponent<CanvasGroup>();
            var screenGroup = activeScreen.GetComponent<CanvasGroup>();
            screenGroup.interactable = false;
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
                screenGroup.interactable = true;
                EventSystem.current.SetSelectedGameObject(null);
            }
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
            view.SoundState.text = audio.SoundEnabled ? "On" : "Off";
            view.MusicState.text = audio.MusicEnabled ? "On" : "Off";
        }
    }
}
