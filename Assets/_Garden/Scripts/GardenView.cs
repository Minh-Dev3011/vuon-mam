using UnityEngine;
using UnityEngine.UI;

namespace VuonMam
{
    public sealed class GardenView : MonoBehaviour
    {
        public RectTransform Frame;
        public RectTransform Home;
        public RectTransform Game;
        public RectTransform Result;
        public RectTransform SettingsOverlay;
        public RectTransform SettingsPanel;
        public RectTransform Transition;
        public RectTransform Board;
        public RectTransform TileLayer;
        public RectTransform EffectsLayer;
        public RectTransform[] Slots;

        public Button Play;
        public Button HomeSettings;
        public Button GameSettings;
        public Button Replay;
        public Button ReturnHome;
        public Button CloseSettings;
        public Button Sound;
        public Button Music;

        public Text Remaining;
        public Text ResultTitle;
        public Text ResultSubtitle;
        public Text SoundState;
        public Text MusicState;
        public Image ResultArt;
    }
}
