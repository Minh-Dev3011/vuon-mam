using System;
using System.Collections;
using UnityEngine;

namespace SproutPuzzle
{
    [RequireComponent(typeof(GameUiReferences), typeof(AudioCuePlayer), typeof(UiParticleEmitter))]
    public sealed class RoundController : MonoBehaviour
    {
        [SerializeField] private LevelDefinition level;
        [SerializeField] private CropTileView tilePrefab;
        [SerializeField] private GameArtCatalog art;

        private GameUiReferences view;
        private AudioCuePlayer audio;
        private TileBoardPresenter board;
        private ScreenFlowPresenter screens;
        private SettingsPanelPresenter settings;
        private TileMatchRound round;

        public bool IsBusy { get; private set; }

        private void Awake()
        {
            view = GetComponent<GameUiReferences>();
            audio = GetComponent<AudioCuePlayer>();
            var effects = GetComponent<UiParticleEmitter>();
            board = new TileBoardPresenter(view, tilePrefab, art, audio, effects);
            screens = new ScreenFlowPresenter(view, art, audio, effects);
            settings = new SettingsPanelPresenter(view, audio);
            view.Play.onClick.AddListener(BeginRound);
            view.Replay.onClick.AddListener(BeginRound);
            view.ReturnHome.onClick.AddListener(ReturnHome);
            view.HomeSettings.onClick.AddListener(OpenSettings);
            view.GameSettings.onClick.AddListener(OpenSettings);
            view.CloseSettings.onClick.AddListener(CloseSettings);
        }

        private void BeginRound()
        {
            if (!IsBusy && !settings.IsOpen)
                StartAction(screens.TransitionTo(view.Game, PopulateRound), AudioCue.Button);
        }

        private void PopulateRound()
        {
            var layout = level.Layout();
            round = new TileMatchRound(layout);
            board.Populate(layout, round, Select);
        }

        private void Select(int id)
        {
            if (IsBusy || round == null || screens.ActiveScreen != view.Game || settings.IsOpen ||
                !round.TryPick(id, out var move))
                return;

            StartAction(PlayMove(id, move));
        }

        private IEnumerator PlayMove(int id, TileMove move)
        {
            yield return board.AnimateMove(id, move, round);

            var outcome = round.Outcome;
            if (outcome != RoundOutcome.Playing)
            {
                yield return new WaitForSecondsRealtime(0.2f);
                yield return screens.TransitionTo(view.Result, () => screens.PrepareResult(outcome));
            }
        }

        private void ReturnHome()
        {
            if (!IsBusy && !settings.IsOpen)
                StartAction(screens.TransitionTo(view.Home, ClearRound), AudioCue.Button);
        }

        private void ClearRound()
        {
            board.Clear();
            round = null;
        }

        private void OpenSettings()
        {
            if (!IsBusy && !settings.IsOpen)
                StartAction(settings.Animate(true, screens.ActiveScreen), AudioCue.PopupOpen);
        }

        private void CloseSettings()
        {
            if (!IsBusy && settings.IsOpen)
                StartAction(settings.Animate(false, screens.ActiveScreen), AudioCue.PopupClose);
        }

        private void StartAction(IEnumerator action, AudioCue? cue = null)
        {
            IsBusy = true;
            StartCoroutine(RunAction(action, cue));
        }

        private IEnumerator RunAction(IEnumerator action, AudioCue? cue)
        {
            try
            {
                if (cue.HasValue)
                    audio.Play(cue.Value);
                // Run the setup before Unity dispatches any more input this frame.
                while (action.MoveNext())
                    yield return action.Current;
            }
            finally
            {
                (action as IDisposable)?.Dispose();
                IsBusy = false;
            }
        }
    }
}
