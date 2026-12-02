# Dynasty of Heroes — Unity Android Mobile

This is the **separate Unity mobile game project** for Dynasty of Heroes.

- **Unity mobile project:** this repository, `futurehubdeveloper/UnityAndrioidMobile`.
- **Website and browser game:** [futurehubdeveloper/DynastyofHeros](https://github.com/futurehubdeveloper/DynastyofHeros) — managed independently, with its own clean `main` branch.

## Unity development status

Unity 6.6 (Editor `6000.6.11f1`) is the intended development version. **The latest rebuild is an unverified development prototype, not the finished Android game.** The work includes a main-menu concept, Palace Escape/cutscene foundation, grounded walking tests, character action framework and a Village Escape battle preview. The rebuild still requires integration and testing in the real Unity Editor before an APK can be called playable.

## Canonical source and artwork

Original story dialogue, game rules, and source 3D character files are in the [separate web game repository](https://github.com/futurehubdeveloper/DynastyofHeros/tree/main). Adapt those into Unity without modifying the web version. Preserve the Prince Saw royal-guard exchange, proper doorway movement for royal helpers, the chapter sequence and the rules for tactical combat.

## Clean project guidelines

Commit Unity project's `Assets/`, `Packages/` and `ProjectSettings/` including relevant `.meta` files. **Do not commit `Library/`, `Temp/`, `Obj/`, `Build/`, `Builds/`, `Logs/`, `UserSettings/` or `*.apk`**. Keep the website code out of this mobile repository.

## Next setup step

The dedicated repository is initialized first; the Unity Iteration 2 source needs to be committed as individual project files. Until the source folders are present, cloning this repository alone does **not** produce a launchable Unity project.

The original website repository must remain untouched.
