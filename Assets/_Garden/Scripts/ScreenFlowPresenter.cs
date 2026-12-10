using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SproutPuzzle
{
    internal sealed class ScreenFlowPresenter
    {
        private readonly GameUiReferences view;
        private readonly GameArtCatalog art;
        private readonly AudioCuePlayer audio;
        private readonly UiParticleEmitter effects;

        public ScreenFlowPresenter(GameUiReferences view, GameArtCatalog art, AudioCuePlayer audio, UiParticleEmitter effects)
        {
            this.view = view;
            this.art = art;
            this.audio = audio;
            this.effects = effects;
            ActiveScreen = view.Home;
        }

        public RectTransform ActiveScreen { get; private set; }

        public IEnumerator TransitionTo(RectTransform screen, Action prepare)
        {
            var previousGroup = ActiveScreen.GetComponent<CanvasGroup>();
            previousGroup.interactable = false;
            var curtain = view.Transition;
            curtain.gameObject.SetActive(true);
            yield return CoroutineTween.Tween(0.17f, t =>
                curtain.anchoredPosition = Vector2.right * Mathf.Lerp(-545, 0, CoroutineTween.Smooth(t)));

            previousGroup.interactable = true;
            prepare();
            ActiveScreen = screen;
            EventSystem.current.SetSelectedGameObject(null);
            view.Home.gameObject.SetActive(view.Home == screen);
            view.Game.gameObject.SetActive(view.Game == screen);
            view.Result.gameObject.SetActive(view.Result == screen);
            var nextGroup = screen.GetComponent<CanvasGroup>();
            nextGroup.interactable = false;
            yield return CoroutineTween.Tween(0.22f, t =>
                curtain.anchoredPosition = Vector2.right * Mathf.Lerp(0, 545, CoroutineTween.EaseOut(t)));
            curtain.gameObject.SetActive(false);
            nextGroup.interactable = true;
        }

        public void PrepareResult(RoundOutcome outcome)
        {
            var won = outcome == RoundOutcome.Won;
            view.ResultTitle.text = won ? "Garden Cleared!" : "Tray Full!";
            view.ResultSubtitle.text = won ? "A perfect harvest." : "Try matching three of a kind.";
            view.ResultArt.sprite = won ? art.Illustration : art.Crop(TileKind.Pumpkin);
            audio.Play(won ? AudioCue.Win : AudioCue.Lose);
            if (won)
                effects.Burst(view.Result, art.RoundedSurface, new Vector2(0, -56), 24, 229);
        }
    }
}
