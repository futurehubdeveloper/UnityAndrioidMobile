# Dynasty of Heroes — Unity Native Android

**Dedicated Unity mobile repository** (Unity 6.6 / 6000.6.11f1). The **website and original browser game** live separately in [DynastyofHeros](https://github.com/futurehubdeveloper/DynastyofHeros); neither repository overwrites the other.

## Development checkpoint: Village Escape playable-test candidate (3 December 2026)

The mobile repository now includes a **native Unity C# combat map** that can be opened directly in Unity Editor. It is **not a WebView and does not run HTML/JavaScript gameplay**.

**Implemented as source code:**

- Before Village Escape combat, the bridge cutscene shows General Min Sithu and his sons returning from cutting wood in hitched working pasoes. Watch the scene or tap **Skip to battle**. The three costumes use native Unity skinned meshes and baked walk/run motion.
- Native main menu with New Game (Myanmar / English), Settings, Credits and **Village Escape · Test** button.
- Stage 2 **Village Escape** 16×10 grid plus hut-approach rows, village well, puddles and three-tile golden escape gate.
- All three original heroes versus the Royal Commander and five Royal Guards, with original web-source levels and rank multipliers.
- Player tap/select, legal movement paths, attacks, defend, herbs, end turn and AI guard response.
- Signature actions: General Valor and Hook; Nga Tint Mighty Chop and Shoulder Bash; Nga Pyae Wa Triple Thrust and Rush Line; Royal Commander Cross Slash, healing potions and Battle Frenzy.
- Win when any one hero reaches the gate **or** all enemies are defeated; lose if all heroes are defeated.
- Procedural **articulated 3D test characters** that step as they move; the original source GLB models are present under \`Assets/SourceModels/\` but **not yet wired to the new action system**.
- A separate **bilingual Palace Escape story-script preview** with the approved Prince Saw earthquake/help-the-people exchange. **This is NOT the full playable Palace Escape map yet.**
- Built-in Editor rule-check menu.

**Not yet done:** Unity Editor compilation/play testing, Android device testing, final 3D rigs/expressions/animation clips, full Palace Escape gameplay and polished presentation. The approved six-character wallpaper is not included in GitHub source yet: the shell can load an approved image at \`Assets/Resources/Media/MainMenuParty.png\` when that asset is added, otherwise it uses a warm gradient fallback. Myanmar rendering needs a Unicode Myanmar-capable UI font for production.

## How to play Village Escape in Unity

1. Select **Code → Download ZIP** on this GitHub repository, or \`git clone https://github.com/futurehubdeveloper/UnityAndrioidMobile.git\`.
2. Extract/clone to a NEW folder, e.g. \`D:\Unity\UnityAndrioidMobile\`. Do **not** overwrite the older project.
3. In **Unity Hub → Add project from disk**, choose this folder; open using **Unity 6000.6.11f1**.
4. Wait for Unity to import/compile. In the Unity Editor top menu choose **Dynasty of Heroes → Mobile Test → Create or Open Scene**.
5. Press **▶ Play**. On the main menu choose **VILLAGE ESCAPE · TEST**.
6. Select a hero on the map, choose **Move** and tap a reachable tile; choose **Attack** or a skill and tap a target. Tap **END TURN** to see the enemy squad take its turn.
7. To test the game-ending rules, move **any one hero** to a golden gate tile (x=13–15, y=0) or defeat all enemy guards.
8. Stop Play and select **Dynasty of Heroes → Mobile Test → Run Village Combat Checks**. Read the Console output. Fix any red error before trying Android.
9. With Android Build Support, Android SDK/NDK and OpenJDK installed, switch Build Profiles to Android; choose **Dynasty of Heroes → Mobile Test → Build Android Test APK**. The Editor build output target is \`Builds/Android/DOH_VillageTest.apk\`.

The build command is provided, but **an APK has not been built or verified here**.

## Priority test checklist

- [ ] Open Unity 6000.6.11f1 with no red Console errors
- [ ] Scene setup command works; main menu opens in Play mode
- [ ] Village Escape test starts and shows 3 heroes, commander and 5 guards
- [ ] Walk animation steps; characters never float or cross occupied/blocked tiles
- [ ] Selection, movement, skill targeting, attacks and End Turn work
- [ ] Valor, Shoulder Bash, Triple Thrust, Rush Line, Frenzy, and puddle slips resolve
- [ ] Victory works when **one** hero escapes
- [ ] Victory works when all enemies fall; defeat works when all heroes fall
- [ ] Android build completes and touch controls work on the actual phone

Report the first red Console error with its stack trace if an item fails. Do not mark these items complete without testing.

## Rules source of truth

Story, characters, levels and tactical rules are first validated in the separate web repository:
- [village-battle.js](https://github.com/futurehubdeveloper/DynastyofHeros/blob/main/village-battle.js)
- [village-escape.js](https://github.com/futurehubdeveloper/DynastyofHeros/blob/main/village-escape.js)
- [palace-opening.js](https://github.com/futurehubdeveloper/DynastyofHeros/blob/main/palace-opening.js)
- [palace-language.js](https://github.com/futurehubdeveloper/DynastyofHeros/blob/main/palace-language.js)

New approved web features are subsequently **reimplemented as native Unity mechanics**, not imported as a webpage. See [DEVELOPMENT_WORKFLOW.md](DEVELOPMENT_WORKFLOW.md).

## Source structure

\`\`\`
Assets/Scripts/DOHMobileShell.cs          # Main menu, settings, bilingual script preview
Assets/Scripts/DOHVillageRules.cs         # Native rules and outcomes
Assets/Scripts/DOHVillageGame.cs          # 3D battlefield, input, animation and enemy turns
Assets/Scripts/DOHWalkFigure.cs           # Procedural grounded TEST animation
Assets/Editor/DOHMobileSetup.cs           # Create scene, Android test build
Assets/Editor/DOHVillageRuleChecks.cs     # Rule smoke-test command
Assets/SourceModels/*.glb                 # Original source 3D rigs (not wired yet)
Packages/manifest.json
ProjectSettings/ProjectVersion.txt
\`\`\`

Unity-generated \`Library/\`, \`Temp/\`, \`Builds/\` and APK files are excluded from Git, and the **web project stays untouched**.
