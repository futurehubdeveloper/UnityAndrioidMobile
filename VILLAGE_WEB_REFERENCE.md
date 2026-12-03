# Village Escape web-reference snapshot

**Upstream source:** [futurehubdeveloper/DynastyofHeros](https://github.com/futurehubdeveloper/DynastyofHeros) `main` at commit `08cb30a08fbc7c842ea6d230e8f4e51af3ef93b5`.

The Unity game is written in native C#. The browser game's JavaScript remains an **authoritative design reference**, not a runtime dependency.

## Ported so far

- Heroes: General Min Sithu (54 Legend), Nga Tint (42 Epic), Nga Pyae Wa (34 Master)
- Royal Commander (60 Legend), five Royal Guards (45 Elite)
- Multipliers: Legend ×9, Epic ×7, Master ×5, Elite ×4
- Village grid with hut-step approach, well at (9,5), 10% slip chance on wet tiles
- Movement limits: heroes 3 tiles; guards 2 tiles
- Mighty Chop critical, Shoulder Bash, Triple Thrust, Rush Line, Valor, Battle Frenzy, potions and herbs
- Player win: ANY one hero exits, or all Royal Guards are defeated; player loses if every hero is defeated

## Parity still pending

- Full guard patrol and tactical AI exactly matching `village-battle.js`
- General's Jumping Back Kick
- Original combat presentation, named skill banners, reactions and localized voices
- True original character GLB model rig driving Unity animation instead of procedural test geometry
- Precise enemy behavior and all battle-result dialogues
- A complete Stage 1 Palace Escape, Stage 2 flow and save/resume

The current source must be compiled and played in Unity Editor before changing any checkbox to "verified".
