# Dynasty of Heroes — Web First / Native Unity Port Workflow

## Two clean, independent versions

| Version | GitHub repository | Primary purpose |
| --- | --- | --- |
| Web & browser tactics | `futurehubdeveloper/DynastyofHeros` (`main`) | Design and validate story, scenario, dialogue, character canon, gameplay mechanics and rules |
| Android mobile | `futurehubdeveloper/UnityAndrioidMobile` (`main`) | Reimplement approved content as a native Unity game with improved 3D motion, cinematics, tactical presentation and mobile controls |

**Do not overwrite, merge, or replace one project's files with the other project's files.** Both projects retain their own history and clean, independent source copy.

## Feature pipeline (required)

1. **Develop on the web first.** Build each story beat, level, character, mechanic or battle rule in the browser game.
2. **Review and approve.** Validate gameplay, dialogue in English & Myanmar, chronology, art, character relationships, skill mechanics and victory conditions with the owner.
3. **Record a port specification.** Include the web commit hash, an immutable feature ID, character assets, dialogue IDs, exact rules, scene entry/exit conditions and expected outcomes.
4. **Implement natively in Unity.** Port the intended behavior into C# using Unity scenes, animation and physics; do not embed the web game in a WebView or treat the browser code as a runtime dependency.
5. **Parity tests.** Verify dialog sequence, mission states, combat values, victory/defeat conditions and character roles match the approved web behavior. Visual movement, staging, performance and camera work may be superior in Unity.
6. **Mobile QA.** Check actual Android landscape resolution, touch targets, performance, cutscene playback, doors/obstacles, animation foot planting, save/load and language behavior.
7. **Release only when tested.** Record mobile build number and source web commit.

## Port tracker template

| ID | Web source commit | Web approved | Unity implemented | Unity verified | Android tested |
| --- | --- | --- | --- | --- | --- |
| MENU-001 | pending | Approved visual direction; interaction parity pending | Prototype only | No | No |
| PALACE-001 | pending | Original browser implementation exists; cutscene QA pending | Prototype only | No | No |
| BRIDGE-001 | `ec528c42ca3422d01a9416565a37146795a640ec` | Woodcutting work wrap and bridge beats | Native skinned cast, bilingual dialogue and opening before Village Escape | FBX reimport and pose checks | Pending |
| VILLAGE-002 | pending | Original browser implementation exists; battle QA pending | Prototype only | No | No |

## Acceptance notes

- Palace: Prince Min Saw and guard finish the earthquake exchange and the command to help the people; helpers use the doorway, never the window or wall; dialogue completes before departures.
- Village: no floating characters; battle skills animate in time with damage; correct daze, slip, knockback, battle orders and escape conditions.
- Main menu: warm, low-contrast approved six-character wallpaper with seated Nga Than; accessible clean left menu; distinct New Game MM/EN, Settings and Credits.
- Body and expressions: natural planted feet, turns, gestures, face reactions; inspect imported GLB rigs and author appropriate animation clips.
- This repository holds source project files under `Assets/`, `Packages/`, `ProjectSettings/`; cache/build directories are ignored.

## Project honesty

A web-ready feature is **not automatically Unity-ready**. A Unity preview is **not** a finished Android APK. Record each status separately.
