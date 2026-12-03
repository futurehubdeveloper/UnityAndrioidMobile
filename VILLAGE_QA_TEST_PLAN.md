# Village Escape smoke-test walkthrough

These are test instructions, **not passed results**; Unity Editor and an Android device were not available here.

1. In Unity Hub open the mobile repository with Unity **6000.6.11f1**.
2. Unity Editor menu → **Dynasty of Heroes → Mobile Test → Create or Open Scene**.
3. Press Play. On the main menu select **VILLAGE ESCAPE · TEST**. Watch the three woodcutters approach the bridge in their tucked pasoes, turn toward the patrol, and run for the village. Pause to check the folds over the knees. Let the shot finish or tap **Skip to battle** to open the board. Re-enter from the menu to check that the scene starts fresh.
4. The board should contain General Min Sithu (level 54), Nga Tint (level 42), Nga Pyae Wa (level 34), the Royal Commander (level 60), and five level-45 Royal Guards.
5. Select General Min Sithu. Tap Move, then a reachable tile (maximum 3 steps). His feet should visibly step to the tile. Tiles through the well (9,5) and occupied squares must not be passable.
6. Select Nga Tint, move toward a Royal Guard, select **Pa Khone Tite** and tap a target at range 1. Check 1-tile knockback and 2-turn daze. If blocked, the target should not pass through another unit.
7. Select Nga Pyae Wa. Try **3 Sint Thoe** on a target in spear reach; test **Hlan Soot Htoe** when an enemy occupies a valid three-cell line beyond an empty landing cell.
8. Select General Min Sithu; use **VALOR** and check the buff. Then **END TURN**. Guard animations and AI actions should play. By round 3 the commander should use **Battle Frenzy** (+10 levels, max 60), subject to cooldown.
9. Move any ONE hero to a golden gate tile at x13–15, y0. Result should be Victory even if other heroes are dead.
10. Test the loss condition by allowing the guard squad to defeat all heroes; retry.
11. Run **Dynasty of Heroes → Mobile Test → Run Village Combat Checks** from the Editor menu. Copy the **first red error** including its stack trace if any test fails.
12. Switch Build Profiles to Android; build a test APK and repeat the tap-targeting/skills on a landscape Android device.

## Known limitations to flag

- Test figure models are procedural primitives, **not** the final anime character models; the original rigs are staged but not driving combat yet.
- End-of-stage victory dialogues and complete game progression are not yet connected.
- The first map (Palace Escape) is story-script preview only, not the full playable stealth stage.
- Browser JavaScript and Unity C# should be checked for full parity at the feature level, especially advanced guard AI, timing, and animation skill outcomes.
- Full Myanmar fonts and professionally authored facial performances remain pending.
