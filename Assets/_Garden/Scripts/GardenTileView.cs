using System;
using UnityEngine;
using UnityEngine.UI;

namespace VuonMam
{
    public sealed class GardenTileView : MonoBehaviour
    {
        public Button Button;
        public Image Surface;
        public Image Artwork;
        public Text Placeholder;

        public RectTransform Rect => (RectTransform)transform;

        public void Bind(GardenTile tile, Sprite sprite, Action<int> select)
        {
            gameObject.name = $"Tile {tile.Id:00} {tile.Kind}";
            Artwork.sprite = sprite;
            Artwork.enabled = true;
            Placeholder.enabled = false;
            Button.onClick.AddListener(() => select(tile.Id));
        }

        public void ShowBlocked(bool blocked)
        {
            Button.interactable = !blocked;
            Surface.color = blocked ? new Color(0.48f, 0.55f, 0.45f) : new Color(1f, 0.96f, 0.83f);
            Artwork.color = blocked ? new Color(0.59f, 0.62f, 0.55f) : Color.white;
        }

        public void EnterTray()
        {
            Button.interactable = false;
            Surface.raycastTarget = false;
        }
    }
}
