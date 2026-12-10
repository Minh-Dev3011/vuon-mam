using System;
using UnityEngine;

namespace SproutPuzzle
{
    public enum AudioCue { Button, PopupOpen, PopupClose, Pick, Match, Win, Lose }

    public sealed class AudioCuePlayer : MonoBehaviour
    {
        public const string SoundPreference = "VuonMam.Sound";
        public const string MusicPreference = "VuonMam.Music";

        public AudioSource SoundSource;
        public AudioSource MusicSource;
        [SerializeField] private AudioClip[] cues;

        public event Action<AudioCue> CuePlayed;

        public bool SoundEnabled => PlayerPrefs.GetInt(SoundPreference, 1) == 1;
        public bool MusicEnabled => PlayerPrefs.GetInt(MusicPreference, 1) == 1;

        private void Awake()
        {
            SoundSource.mute = !SoundEnabled;
            MusicSource.mute = !MusicEnabled;
        }

        private void Start() => MusicSource.Play();

        public AudioClip Clip(AudioCue cue) => cues[(int)cue];

        public void Play(AudioCue cue)
        {
            if (!SoundSource.mute)
            {
                SoundSource.PlayOneShot(Clip(cue));
                CuePlayed?.Invoke(cue);
            }
        }

        public void SetSound(bool enabled)
        {
            SetPreference(SoundPreference, SoundSource, enabled);
        }

        public void SetMusic(bool enabled)
        {
            SetPreference(MusicPreference, MusicSource, enabled);
        }

        private static void SetPreference(string key, AudioSource source, bool enabled)
        {
            PlayerPrefs.SetInt(key, enabled ? 1 : 0);
            PlayerPrefs.Save();
            source.mute = !enabled;
        }
    }
}
