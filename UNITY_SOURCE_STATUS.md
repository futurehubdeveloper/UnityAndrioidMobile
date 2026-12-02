# Unity source transfer checklist

## Repository separation

- Web/browser source of truth: `futurehubdeveloper/DynastyofHeros`, branch `main`.
- Unity mobile source of truth: `futurehubdeveloper/UnityAndrioidMobile`, branch `main`.
- Never copy Unity's generated Library/Temp/Build folders to GitHub.
- Never put Unity scripts into the web site's root.

## Latest prepared local Unity source inventory (Iteration 2)

```
Assets/
  Editor/
    DOHBattleSelfTest.cs
    DOHOriginalModelImport.cs
    DOHCleanSetup.cs
  Resources/
    Media/
      MainMenuParty.png
    Characters/                  # originals imported separately
  Scripts/
    DOHCanonStory.cs
    DOHPrototypeBiped.cs
    DOHModelFactory.cs
    DOHCleanGame.cs
    DOHBattlePreview.cs
    DOHCharacterPerformance.cs
    DOHBattleRules.cs
Packages/
  manifest.json
ProjectSettings/
  ProjectVersion.txt
README_START_HERE.md
```

**Status:** This inventory describes the previously prepared local `DOH_Unity_Rebuild_Iteration2_2026-12-02.zip` source. It does **not** mean that these files have already been committed to this repo. The game cannot be opened from this repository until the project source is transferred.

## Original browser sources to preserve as references

- `palace-opening.js`, `palace-language.js`: dialogue, Prince Saw escort and royal party escape.
- `palace-motion.js`, `palace-walker.js`: former browser animation behavior.
- `village-battle.js`, `village-escape.js`, `village-opening.js`: combat rules and story.
- `assets/game/palace-models/*.glb`: existing basic rigged models (no recorded animation clips).
- `assets/game/village-opening/*.glb`: existing rigged models.

## Acceptance before Android release

- First-load video -> approved six-character wallpaper -> functioning EN/MM menu.
- Complete EN/MM dialogue, especially Prince Saw ordering aid and the loyal escort.
- Door crossings only through doorways; no wall collision or window-exit bugs.
- Grounded movement without foot sliding.
- Battle action timings, targeting and turn outcomes validated against the browser rules.
- Two-stage progression and Android build validated in Unity Editor.
