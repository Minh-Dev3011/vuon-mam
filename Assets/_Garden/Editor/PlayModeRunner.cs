using System;
using System.Collections;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SproutPuzzle.Editor
{
    [InitializeOnLoad]
    public static class PlayModeRunner
    {
        private const string Pending = "SproutPuzzle.PlayModePending";
        private const string Recording = "SproutPuzzle.RecordClip";
        private static IEnumerator routine;
        private static int previousSound;
        private static int previousMusic;

        static PlayModeRunner()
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
            ProjectChecks.VerifyScene();
            ProjectChecks.VerifyGameplay();
            ProjectChecks.VerifyArt();
            SessionState.SetBool(Recording, record);
            SessionState.SetBool(Pending, true);
            EditorApplication.delayCall += EditorApplication.EnterPlaymode;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Pending, false))
                return;

            previousSound = PlayerPrefs.GetInt(GameAudio.SoundPreference, -1);
            previousMusic = PlayerPrefs.GetInt(GameAudio.MusicPreference, -1);
            routine = SessionState.GetBool(Recording, false)
                ? GameplayRecorder.Record()
                : GameplayTests.Run();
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
            RestorePreference(GameAudio.SoundPreference, previousSound);
            RestorePreference(GameAudio.MusicPreference, previousMusic);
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
