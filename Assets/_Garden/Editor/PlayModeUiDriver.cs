using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SproutPuzzle.Editor
{
    internal static class PlayModeUiDriver
    {
        internal static void Click(Button button)
        {
            PuzzleValidation.Check(button.IsInteractable(), $"Cannot click {button.name}.");
            var system = EventSystem.current;
            var pointer = PointerAt(button);
            var hits = new List<RaycastResult>();
            system.RaycastAll(pointer, hits);
            PuzzleValidation.Check(hits.Count > 0 &&
                ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject) == button.gameObject,
                $"Raycast at {button.name} hit {(hits.Count > 0 ? hits[0].gameObject.name : "nothing")}.");
            ExecuteEvents.Execute(button.gameObject, pointer, ExecuteEvents.pointerClickHandler);
        }

        internal static PointerEventData PointerAt(Button button)
        {
            Canvas.ForceUpdateCanvases();
            return new PointerEventData(EventSystem.current)
            {
                position = RectTransformUtility.WorldToScreenPoint(null, button.transform.position),
                button = PointerEventData.InputButton.Left
            };
        }

        internal static CropTileView FindTile(GameUiReferences view, int id)
        {
            var prefix = $"Tile {id:00} ";
            foreach (Transform child in view.TileLayer)
                if (child.name.StartsWith(prefix, StringComparison.Ordinal))
                    return child.GetComponent<CropTileView>();
            throw new InvalidOperationException($"Tile {id} was not found on the board.");
        }
    }
}
