using System;
using System.Collections;
using UnityEngine;

namespace VuonMam
{
    [RequireComponent(typeof(GardenView), typeof(GardenAudio), typeof(GardenEffects))]
    public sealed class GardenGame : MonoBehaviour
    {
        [SerializeField] private GardenLevel level;
        [SerializeField] private GardenTileView tilePrefab;
        [SerializeField] private GardenArt art;

        private GardenView view;
        private GardenAudio audio;
        private GardenBoard board;
        private GardenScreens screens;
        private GardenRound round;

        public bool IsBusy { get; private set; }

        private void Awake()
        {
            view = GetComponent<GardenView>();
            audio = GetComponent<GardenAudio>();
            var effects = GetComponent<GardenEffects>();
            board = new GardenBoard(view, tilePrefab, art, audio, effects);
            screens = new GardenScreens(view, art, audio, effects);
            view.Play.onClick.AddListener(BeginRound);
            view.Replay.onClick.AddListener(BeginRound);
            view.ReturnHome.onClick.AddListener(ReturnHome);
            view.HomeSettings.onClick.AddListener(OpenSettings);
            view.GameSettings.onClick.AddListener(OpenSettings);
            view.CloseSettings.onClick.AddListener(CloseSettings);
        }

        private void BeginRound()
        {
            if (!IsBusy && !screens.SettingsOpen)
                StartAction(screens.TransitionTo(view.Game, PopulateRound), GardenCue.Button);
        }

        private void PopulateRound()
        {
            var layout = level.Layout();
            round = new GardenRound(layout);
            board.Populate(layout, round, Select);
        }

        private void Select(int id)
        {
            if (IsBusy || round == null || !screens.CanSelectTile || !round.TryPick(id, out var move))
                return;

            StartAction(PlayMove(id, move));
        }

        private IEnumerator PlayMove(int id, GardenMove move)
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
            if (!IsBusy && !screens.SettingsOpen)
                StartAction(screens.TransitionTo(view.Home, ClearRound), GardenCue.Button);
        }

        private void ClearRound()
        {
            board.Clear();
            round = null;
        }

        private void OpenSettings()
        {
            if (!IsBusy && !screens.SettingsOpen)
                StartAction(screens.AnimateSettings(true), GardenCue.PopupOpen);
        }

        private void CloseSettings()
        {
            if (!IsBusy && screens.SettingsOpen)
                StartAction(screens.AnimateSettings(false), GardenCue.PopupClose);
        }

        private void StartAction(IEnumerator action, GardenCue? cue = null)
        {
            IsBusy = true;
            StartCoroutine(RunAction(action, cue));
        }

        private IEnumerator RunAction(IEnumerator action, GardenCue? cue)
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
