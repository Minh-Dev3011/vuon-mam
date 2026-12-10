using UnityEngine;

namespace SproutPuzzle
{
    [CreateAssetMenu(menuName = "Sprout Garden/Game Art Catalog")]
    public sealed class GameArtCatalog : ScriptableObject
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
