using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SproutPuzzle
{
    internal sealed class SettingsPanelPresenter
    {
        private readonly GameUiReferences view;
        private readonly AudioCuePlayer audio;

        public SettingsPanelPresenter(GameUiReferences view, AudioCuePlayer audio)
        {
            this.view = view;
            this.audio = audio;
            view.Sound.onClick.AddListener(ToggleSound);
            view.Music.onClick.AddListener(ToggleMusic);
            RefreshSettings();
        }

        public bool IsOpen => view.SettingsOverlay.gameObject.activeSelf;

        public IEnumerator Animate(bool opening, RectTransform activeScreen)
        {
            if (opening)
                RefreshSettings();
            var settings = view.SettingsOverlay.GetComponent<CanvasGroup>();
            var screenGroup = activeScreen.GetComponent<CanvasGroup>();
            screenGroup.interactable = false;
            settings.interactable = false;
            view.SettingsOverlay.gameObject.SetActive(true);
            yield return CoroutineTween.Tween(opening ? 0.21f : 0.15f, t =>
            {
                var progress = opening ? CoroutineTween.EaseOut(t) : 1 - CoroutineTween.Smooth(t);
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
            audio.Play(AudioCue.Button);
            RefreshSettings();
        }

        private void ToggleMusic()
        {
            audio.SetMusic(!audio.MusicEnabled);
            audio.Play(AudioCue.Button);
            RefreshSettings();
        }

        private void RefreshSettings()
        {
            view.SoundState.text = audio.SoundEnabled ? "On" : "Off";
            view.MusicState.text = audio.MusicEnabled ? "On" : "Off";
        }
    }
}
