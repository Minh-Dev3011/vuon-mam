using System;
using System.Collections;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SproutPuzzle.Editor
{
    [InitializeOnLoad]
    public static class PlayModeBatchRunner
    {
        private const string Pending = "SproutPuzzle.PlayModePending";
        private const string Recording = "SproutPuzzle.RecordClip";
        private static IEnumerator routine;
        private static int previousSound;
        private static int previousMusic;

        static PlayModeBatchRunner()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        public static void Run()
        {
            MainSceneBuilder.Build();
            RunExisting();
        }

        public static void RunExisting() => Start(false);
        public static void Record() => Start(true);

        private static void Start(bool record)
        {
            EditorSceneManager.OpenScene(MainSceneBuilder.ScenePath);
            PuzzleValidation.VerifyScene();
            PuzzleValidation.VerifyGameplay();
            PuzzleValidation.VerifyArt();
            SessionState.SetBool(Recording, record);
            SessionState.SetBool(Pending, true);
            EditorApplication.delayCall += EditorApplication.EnterPlaymode;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Pending, false))
                return;

            previousSound = PlayerPrefs.GetInt(AudioCuePlayer.SoundPreference, -1);
            previousMusic = PlayerPrefs.GetInt(AudioCuePlayer.MusicPreference, -1);
            routine = SessionState.GetBool(Recording, false)
                ? GameplayClipRecorder.Record()
                : GameplayPlayModeChecks.Run();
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
            RestorePreference(AudioCuePlayer.SoundPreference, previousSound);
            RestorePreference(AudioCuePlayer.MusicPreference, previousMusic);
            PlayerPrefs.Save();
            EditorApplication.Exit(exitCode);
        }

        private static void RestorePreference(string key, int value)
        {
            if (value == -1)
                PlayerPrefs.DeleteKey(key);
            else
                PlayerPrefs.SetInt(key, value);
        }
    }
}
