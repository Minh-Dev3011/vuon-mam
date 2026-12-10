using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace VuonMam
{
    internal sealed class GardenBoard
    {
        private readonly GardenView view;
        private readonly GardenTileView tilePrefab;
        private readonly GardenArt art;
        private readonly GardenAudio audio;
        private readonly GardenEffects effects;
        private readonly Dictionary<int, GardenTileView> tileViews = new();

        public GardenBoard(GardenView view, GardenTileView tilePrefab, GardenArt art, GardenAudio audio,
            GardenEffects effects)
        {
            this.view = view;
            this.tilePrefab = tilePrefab;
            this.art = art;
            this.audio = audio;
            this.effects = effects;
        }

        public void Populate(GardenTile[] layout, GardenRound round, Action<int> select)
        {
            Clear();
            foreach (var tile in layout)
            {
                var instance = Object.Instantiate(tilePrefab, view.TileLayer);
                instance.Rect.anchoredPosition = tile.Position;
                instance.Bind(tile, art.Crop(tile.Kind), select);
                tileViews.Add(tile.Id, instance);
            }
            RefreshCoverage(round);
        }

        public void Clear()
        {
            foreach (var tile in tileViews.Values)
                Object.Destroy(tile.gameObject);
            tileViews.Clear();
        }

        public IEnumerator AnimateMove(int id, GardenMove move, GardenRound round)
        {
            audio.Play(GardenCue.Pick);
            var selected = tileViews[id];
            selected.Rect.SetParent(view.EffectsLayer, true);
            selected.EnterTray();
            RefreshCoverage(round);
            return AnimateTrayMove(selected.Rect, move, round.Tray);
        }

        private IEnumerator AnimateTrayMove(RectTransform selected, GardenMove move, IReadOnlyList<int> remaining)
        {
            var startingSize = selected.sizeDelta;
            var traySize = view.Slots[0].sizeDelta - Vector2.one * 2;
            yield return GardenMotion.Tween(0.075f, t =>
                selected.localScale = Vector3.one * Mathf.Lerp(1, 1.12f, GardenMotion.EaseOut(t)));

            yield return MoveTray(move.BeforeMatch, 0.205f, selected, t =>
            {
                selected.sizeDelta = Vector2.Lerp(startingSize, traySize, GardenMotion.EaseOut(t));
                selected.localScale = Vector3.one * (1 + 0.12f * (1 - t));
                selected.localEulerAngles = new Vector3(0, 0, 12 * Mathf.Sin(t * Mathf.PI));
            });

            if (move.Matched.Length > 0)
            {
                yield return ClearMatch(move.Matched);
                yield return MoveTray(remaining, 0.135f);
            }
        }

        private IEnumerator ClearMatch(int[] matched)
        {
            audio.Play(GardenCue.Match);
            var middle = tileViews[matched[1]].Rect.anchoredPosition;
            effects.Burst(view.EffectsLayer, art.RoundedSurface, middle, 18, 146);
            yield return GardenMotion.Tween(0.23f, progress =>
            {
                var scale = progress < 0.34f
                    ? Mathf.Lerp(1, 1.14f, progress / 0.34f)
                    : Mathf.Lerp(1.14f, 0.06f, GardenMotion.EaseOut(Mathf.InverseLerp(0.34f, 1, progress)));
                foreach (var id in matched)
                    tileViews[id].Rect.localScale = Vector3.one * scale;
            });
            foreach (var id in matched)
            {
                Object.Destroy(tileViews[id].gameObject);
                tileViews.Remove(id);
            }
        }

        private IEnumerator MoveTray(IReadOnlyList<int> ids, float duration, RectTransform flying = null,
            Action<float> animateFlight = null)
        {
            var starts = new Vector2[ids.Count];
            var targets = new Vector2[ids.Count];
            var rects = new RectTransform[ids.Count];
            for (var i = 0; i < ids.Count; i++)
            {
                rects[i] = tileViews[ids[i]].Rect;
                starts[i] = rects[i].anchoredPosition;
                targets[i] = view.EffectsLayer.InverseTransformPoint(view.Slots[i].position);
            }
            yield return GardenMotion.Tween(duration, progress =>
            {
                for (var i = 0; i < rects.Length; i++)
                {
                    var position = Vector2.Lerp(starts[i], targets[i], GardenMotion.Smooth(progress));
                    if (rects[i] == flying)
                    {
                        position += new Vector2(39, 21) * Mathf.Sin(progress * Mathf.PI);
                        animateFlight?.Invoke(progress);
                    }
                    rects[i].anchoredPosition = position;
                }
            });
        }

        private void RefreshCoverage(GardenRound round)
        {
            foreach (var entry in tileViews)
                if (round.IsOnBoard(entry.Key))
                    entry.Value.ShowBlocked(round.IsBlocked(entry.Key));
        }
    }
}
