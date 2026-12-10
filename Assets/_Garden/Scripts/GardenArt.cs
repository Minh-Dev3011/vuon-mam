using UnityEngine;

namespace VuonMam
{
    [CreateAssetMenu(menuName = "Sprout Garden/Garden Art")]
    public sealed class GardenArt : ScriptableObject
    {
        public Sprite[] Crops;
        public Sprite RainBackground;
        public Sprite HomeBackground;
        public Sprite HomeWordmark;
        public Sprite SettingsIcon;
        public Sprite Illustration;
        public Sprite RoundedSurface;

        public Sprite Crop(TileKind kind) => Crops[(int)kind];
    }
}
