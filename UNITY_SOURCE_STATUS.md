# Native Unity rebuild progress — 2026-12-03

**Target:** Finish a genuinely playable native Android version of the first two maps. **Priority:** Village Escape combat first; Palace Escape second.

| Module | Code uploaded to GitHub | Compiled in Unity | Play-tested on PC | Verified APK |
| --- | --- | --- | --- | --- |
| Native main menu + Settings + Credits | YES (basic) | NO | NO | NO |
| Village Escape tactical board/rules | YES (playable-test candidate) | NO | NO | NO |
| Unit movement and combat test figures | YES (procedural test rig) | NO | NO | NO |
| Bridge opening and working pasoes | YES (native skinned FBX cast, clips and bilingual scene) | NO | NO | NO |
| Original GLB source models | YES (4 source GLBs) | NO | NO | NO |
| Palace story sequence | PARTIAL text preview only | NO | NO | NO |
| Full Palace Escape stealth gameplay | NO | NO | NO | NO |
| Approved wallpaper asset in GitHub | NO (available in prior exported ZIP) | — | — | — |
| Final quality 3D animation / facial expressions | NO | NO | NO | NO |

**What completion means:** A Unity project that opens cleanly, contains both fully playable maps, runs on Android, respects exact story and gameplay rules from the approved web game, and passes real device QA. This is **not finished yet**.

The separate website/browser repo \`futurehubdeveloper/DynastyofHeros\` remains untouched.


## Automated checks (3 December 2026)

- **PASS:** .NET 8 C# Village rules compiled and **18/18** unit smoke tests succeeded.
- **PASS:** All **6 Unity C# scripts** parsed with Roslyn (no syntax errors).
- **NOT RUN:** Unity Editor project compilation, scene rendering and gameplay.
- **NOT RUN:** Android APK build and device play-test.

[Verified GitHub Actions check](https://github.com/futurehubdeveloper/UnityAndrioidMobile/actions/runs/47060840117)
