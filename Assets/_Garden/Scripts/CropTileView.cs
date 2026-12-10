using System;
using UnityEngine;
using UnityEngine.UI;

namespace SproutPuzzle
{
    public sealed class CropTileView : MonoBehaviour
    {
        public Button Button;
        public Image Surface;
        public Image Face;
        public Image Depth;
        public Image Artwork;

        public RectTransform Rect => (RectTransform)transform;

        public void Bind(TilePlacement tile, Sprite sprite, Action<int> select)
        {
            gameObject.name = $"Tile {tile.Id:00} {tile.Kind}";
            Artwork.sprite = sprite;
            Button.onClick.AddListener(() => select(tile.Id));
        }

        public void ShowBlocked(bool blocked)
        {
            Button.interactable = !blocked;
            Surface.color = blocked ? new Color32(82, 86, 57, 255) : new Color32(160, 139, 91, 255);
            Face.color = blocked ? new Color32(167, 169, 115, 255) : new Color32(255, 239, 203, 255);
            Depth.color = blocked ? new Color32(87, 96, 58, 255) : new Color32(186, 166, 119, 255);
            Artwork.color = blocked ? new Color32(165, 169, 140, 255) : Color.white;
        }

        public void EnterTray()
        {
            Button.interactable = false;
            Surface.raycastTarget = false;
        }
    }
}
