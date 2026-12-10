# Sprout Garden

Sprout Garden is a Unity 2D tile-matching demo for a Technical Art internship exercise. Pick crops from the board and match three of a kind in the tray. The demo focuses on a cohesive visual style and clear feedback when a tile is selected, lands in the tray, joins a match, or ends the round.

## Run the project

1. Open the project in Unity Hub using Unity **6000.6.8f1**. It uses URP with the 2D Renderer.
2. Open [Main](Assets/Scenes/Main.unity), select a 9:16 aspect ratio in the Game view, and enter Play Mode.
3. Select **Play**, then tap or click an uncovered tile. Three matching tiles in the tray clear together. Open **Settings** to control audio.

The project supports mouse and touch through the Unity Input System.

## Demo scope

| Screen | Features |
| --- | --- |
| Home | **Play** opens the game. The gear opens **Settings**. |
| Game | One level with 24 tiles across two layers, eight crop types, and a seven-slot tray. Covered tiles appear dim and cannot be selected. |
| Result | Shows the round outcome. **Play Again** resets the board and **Home** returns to the main menu. |
| Settings | Shared panel for Home and Game with **Sound Effects**, **Music**, and **Close**. |

**Art direction.** The Home and Game screens share an after-the-rain garden theme. Home combines a title wordmark, a full-screen harvest illustration, and mint-green controls. On the board, ivory paper tiles sit over a teal background. Colored particles burst from the tray when a match clears. See [Art and credits](Docs/Art.md) for asset sources and licenses. The music and seven sound effects were made for the demo.

**Rules.** Uncovered tiles fly to the tray and join tiles of the same type. A group of three clears and the remaining tiles close the gap. The game resolves matches before checking tray capacity. Clear the board and its last match to win. A full tray after match resolution ends the round.

## Seven-day plan

| Day | Work | Check |
| --- | --- | --- |
| 1 | Create the project and Main scene. Choose a theme and sketch the level, Home, Game, Result, and Settings. | Confirm the board and tray fit at 9:16. |
| 2 | Build the tile prefab and tray with placeholders. Add coverage, selection, matching, and round outcomes. | Run the win, loss, and seventh-slot match routes with placeholders. |
| 3 | Wire the screen flow and shared Settings panel. Connect the audio controls. | Verify both outcomes, replay, return to Home, and input blocking while Settings is open. |
| 4 | Finish the eight crop icons, backgrounds, tray, controls, and panels. | Check crop recognition at phone size and contrast between uncovered and covered tiles. |
| 5 | Animate presses, screen transitions, tile selection, flights, matches, and tray movement. | Verify that the tile stays easy to follow and the final match resolves before Result. |
| 6 | Add sound cues and adjust audio levels. Test fast taps, mid-round Settings, and repeated replays. | Verify audio toggles and confirm that input stays consistent. |
| 7 | Check a clean clone, review asset credits, and record the submission video. | Confirm the project runs and the video shows Settings and a full winning round. |

## Level layout

Each of the eight crop types appears three times. Sixteen upper tiles form three tight groups, with the center group offset downward. The eight lower tiles are offset so parts of their icons remain visible. A lower tile becomes selectable once all tiles covering it have been removed.

### Test routes

Use the ID on each `Tile NN` object in the Unity Hierarchy during Play Mode. The [level checks](Assets/_Garden/Editor/PuzzleValidation.cs) contain the same routes.

- **Win.** Select `08 10 14 09 13 00 15 19 03 12 22 02 11 18 01 16 20 05 17 21 04 23 06 07`. The board and tray clear.
- **Loss.** Select `08 09 15 11 16 12 17`. The tray fills with seven different crops and shows **Tray Full!**
- **Match in the seventh slot.** Select `08 09 15 11 16 10 14`. The three strawberries clear and the round continues with four different crops in the tray.
- **Covered tile.** Tile `01` is locked at the start. Remove `09 10 11 12` to uncover it.

## Project layout and verification

- `Assets/Scenes/Main.unity` contains the Canvas and screen hierarchy. The UI can be edited directly in Unity.
- `Assets/_Garden/Data/Harvest.asset` stores each tile's crop type, placement, and layer. `TileMatchRound` owns the rules and tray state. `RoundController` coordinates round actions. `TileBoardPresenter` manages tile views and tray animations, `ScreenFlowPresenter` handles transitions and results, and `SettingsPanelPresenter` manages the audio settings panel.
- `Assets/_Garden/Prefabs/CropTile.prefab` serves all eight crop types. Source assets are in `Art` and `Audio`.
- The Unity batch check opens the saved scene, exercises the UI through raycast clicks, and verifies win and loss, replay, Settings, visual effects, and audio cues. A failed check makes the Editor exit with a nonzero code.

```powershell
& $editorPath -batchmode -nographics -projectPath (Get-Location).Path `
  -executeMethod SproutPuzzle.Editor.PlayModeBatchRunner.RunExisting -logFile "$env:TEMP/SproutGarden-check.log"
```

Set `$editorPath` to the path to Unity **6000.6.8f1** and run the command from the project directory.

## Submission checklist

- The project runs from a clean GitHub or GitLab clone. Include `Assets`, `Packages`, `ProjectSettings`, and the Unity `.meta` files.
- The video runs continuously from Home through Settings and a winning round.
