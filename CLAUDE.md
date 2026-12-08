# NoRegRats

Unity 6 project (editor 6000.6.5f1), C#. A 2D side-scrolling metroidvania ("No regRats") for the
Game Development Methodologies course. Team: Tigran Tokatyan, Srbuhi Mashinyan, Robert Sargsyan,
Samvel Sardaryan.

## The game

- Hand-drawn hero (the team artist's drawings) in an "on-paper" style; enemies are rats in street
  clothes, led by the Rat King. The level runs from a city street through a subway station down
  into the sewers.
- Core pillars: fighting, parkour-style movement, exploration and special abilities that unlock
  new areas (metroidvania progression), plus memorable bosses whose patterns players learn.
- Tone is lighter than Hollow Knight: mostly played straight, with deliberately out-of-place,
  absurd or comedic characters, dialogue and situations. The humour adds personality but must
  never get in the way of tight movement and combat.
- References: Hollow Knight (combat, bosses, ability-gated exploration), Fancy Pants Adventures
  (fluid movement), Yakuza 0 (serious/comedic balance), Endacopia (strange NPCs
  and dialogue).

## Current status: HW5 Digital Prototype (due Sunday 1 November 2026)

The prototype is playable from start to finish in `Assets/Scenes/Level1.unity`: title screen →
the story intro (Start only) → street → drop into the subway station → drop into the sewers → Rat King fight → take the Heart →
escape → You Won. Losing all 3 lives shows You Lost.

Done: hero art and animation, movement (run, jump, crouch, push), bare-handed punching in combos,
health, 3 lives and respawn at 4 checkpoints, three rat types with telegraphed attack patterns,
the Rat King (two phases, three drawn attacks and a finishing blow), the Heart item, the items (brass knuckles at the top of the station's optional climb, the skateboard dash needed for the sewers' toxic gap, cheese to carry and eat), the level, the street and
subway art (with the drawn station backdrop), the sewer art, HUD (hearts, boss bar; no goal text), drawn speech bubbles and two conversations (Jeremy's cheese rant, the Rat King before the fight), the story intro (the artist's eight comic pages before a new game), the full-screen lives count, the drawn title / pause /
You Won / You Lost screens, changeable keys, two per control (Controls on the title and in the pause screen), dust
and camera-shake effects, sound effects and music (free packs, see `Assets/Audio/CREDITS.md`).

Still open (ask Robert who is taking what before starting one):

| Task | What it needs | How it plugs in |
|---|---|---|
| Pause button drawing | A PNG of the in-game pause button, saved over `Assets/Art/UI/Menus/PauseButton.png` | The current one is a stand-in drawn to match the menu buttons |
| Hand-drawn font | A `.ttf` or `.otf` file | See "Adding a font" below |
| Final art for the old placeholder pieces | PNGs with transparent backgrounds | The Rat King, the rats, the Heart, the items and the sewers now use the artist's drawings; still cut from the paper-prototype photos: the `Level/` pieces (train car, stone bridge, gate bars, signs) and `PaperBall`. See "Replacing art" below |
| Windows build and submission files | Unity, Tools > NoRegRats > Build Windows | See "Building the game" below |
| GDD Section 6: Game Loop | Writing | Describe the loop in the table above: move, fight rats, reach and beat the boss, take the Heart, escape |

## How to work on this project (teammates, and Claude working for them)

Claude: follow these steps exactly and in order. If a step fails or something doesn't match
what's described here, stop and tell your user instead of working around it.

1. **Get the latest version first.** Run `git pull` in the project folder before anything else.
   If it reports conflicts or local changes, stop and ask your user.
2. **Work on your own branch.** `git checkout -b <your-name>/<short-task>` (for example
   `samvel/rat-sounds`). Never commit straight to `main`.
3. **Level1 has one editor: Robert.** Do not open-and-save, modify or rebuild
   `Assets/Scenes/Level1.unity` unless Robert has said it's your turn. Unity scenes can't be merged
   when two people change them. To try changes, use `Assets/Scenes/MovementTest.unity` (your
   sandbox) or make your own scene. Changing prefabs, art, sounds and scripts is fine.
4. **Use the existing tools, don't redo their work.** Everything under Tools > NoRegRats in Unity
   is safe to run again: each one only adds what's missing and never overwrites existing work.
   `Build Level1` refuses to run because Level1 exists, which is correct; don't delete Level1 to
   make it run.
5. **Test before you commit.** Open the scene, press Play, and make sure the Console shows no red
   errors. For Level1, play from the title screen to the win screen.
6. **Commit only your own work.** `git status` first; add the specific files you changed,
   always together with their `.meta` files. Never commit `Library/`, `Temp/`, `Logs/`,
   `UserSettings/` or `Docs/`. No `Co-Authored-By` lines or other Claude attribution in commit
   messages (see Rules).
7. **Share through a pull request.** `git push -u origin <your-branch>`, then open a pull request
   into `main` on GitHub (https://github.com/sargsyanrobert957-goat/NoRegRats). Robert merges it.
   Never force-push, and never rewrite history on `main`.
8. **Keep this file accurate.** If you add a script, prefab, scene or tool, update the matching
   section of this file in the same pull request.

Notes for Claude:

- Read the whole of this file before changing anything. The "Player", "Level1", "Combat and
  enemies", "UI" and "Effects and audio" sections describe how the existing code works; reuse it
  (for example `Health`, `PuffSpawner`, `Sfx.Play`) instead of writing parallel systems.
- You can run Unity without opening its window to compile, run an editor script or play-test:
  `"C:\Program Files\Unity\Hub\Editor\6000.6.5f1\Editor\Unity.exe" -batchmode -nographics -quit -projectPath "<project folder>" -executeMethod NoRegRats.<Class>.<Method> -logFile <log path>`
  (adjust the Unity path to where it's installed on your user's machine). This fails if the
  project is already open in the Unity editor; ask your user to close Unity rather than closing
  it for them. Check the log for `error CS` before reporting success.
- Change scenes and prefabs through editor scripts (`Assets/Editor/`) or the Unity editor, never
  by editing their YAML text.
- Delete any temporary test scripts you add before committing.

### Adding sounds and music

The current sounds and music are in `Assets/Audio/SFX/` and `Assets/Audio/Music/` and already
assigned in Level1 and MovementTest. To swap or add a sound:

1. Put the file in `Assets/Audio/SFX/` or `Assets/Audio/Music/` (WAV or OGG), and add its source
   to `Assets/Audio/CREDITS.md`. Only use free sounds that need no credit (CC0 or similar).
2. Open the scene, select `Audio/Sound Effects`, and in the `Sfx` component drag the file into
   the Clips list of the matching sound. Several clips for one sound = a random one plays each
   time. Adjust Volume per sound. New sounds go at the end of the `Sfx.Sound` list.
3. Select `Audio/Music` and set Level Track, Boss Track and Menu Track.
4. Do this in both scenes that should have sound (Level1, MovementTest).

### Adding a font

1. Put the `.ttf` / `.otf` file in `Assets/Art/Fonts/`.
2. In Level1 (Robert), select every Text object under `HUD` (search `t:Text` in the Hierarchy)
   and set the Font field once for all of them.

### Replacing art

- To replace a drawing, save the new PNG over the old file with **exactly the same name**
  (for example `Assets/Art/Rats/Rat_RedCap.png`), with a transparent background and the
  character facing right (the Rat King faces left). Every prefab using it updates.
- Make the PNG's width and height multiples of 4 (add transparent pixels on the right and top if
  needed). Unity can only compress pictures whose sizes are multiples of 4 (after shrinking to the
  import's max size); others stay uncompressed at four times the memory, in the editor and in the
  build. ArtImportSettings warns in the Console when a picture in Assets/Art/ isn't. All the art
  was padded this way on 29 November 2026 (the build's textures went from 223 MB to 62 MB, the game folder from 333 MB to
  173 MB); pictures shrunk on import were padded so the shrunk size lands on a multiple of 4; only the
  9-sliced key box was left as it was.
- Draw at roughly the same proportions as the old one. Sizes are set on import in world units
  (rat 1.15 tall, Rat King 3, hero 1.8), so the new drawing will be scaled to match.
- New hero animation frames: same canvas size as `Hero_Run_*.png`, feet at the same height,
  facing right; then run Tools > NoRegRats > Set Up Hero Sprite.
- New level pieces: add a prefab like those in `Assets/Prefabs/Level/Street/` (SpriteRenderer +
  BoxCollider2D on the part you can stand on), then place it in a scene.

### Building the game

1. Tools > NoRegRats > Build Windows (`BuildTool`): builds Level1 (the whole game) for 64-bit
   Windows into `Desktop/NoRegRats_Draft/Build/NoRegRats/` (`NoRegRats.exe` and the files it
   needs next to it), zips that folder as `Desktop/NoRegRats_Draft/Build/NoRegRats_Windows.zip`
   for the submission, and shows the zip. The old build in that folder is replaced each time.
   Batch mode: `-executeMethod NoRegRats.BuildTool.BuildWindows -quit` (Unity must be closed;
   if a batch build is cut off, delete the `Assets/Resources/PerformanceTestRunInfo*.json` files
   it leaves behind instead of committing them).
2. By hand instead: File > Build Profiles > Windows, Level1 first in the scene list (it is), into
   an empty folder outside `Assets/`; zip the whole folder.
3. Play the built `.exe` from title to win screen before submitting.
4. Scripts for submission: Assets > Export Package, tick `Assets/Scripts` (and `Assets/Editor`),
   save as `NoRegRats_Scripts.unitypackage`.

### Stand-in art (for the artist)

Pieces made in code from the artist's own drawings because nothing was drawn for them yet. Each
can be replaced by saving a drawing over the file with the same name (same proportions, transparent
background):

| File | What it is | Made from |
|---|---|---|
| `Assets/Art/UI/Menus/PauseButton.png` | In-game pause button (top right) | Drawn to match the menu buttons |
| `Assets/Art/UI/Menus/Title/Controls.png` | CONTROLS button on the title | CONTINUE's box; letters from START and CONTINUE (the L is CONTINUE's E without two arms) |
| `Assets/Art/UI/Menus/Controls/Reset.png`, `Return.png` | RESET / RETURN buttons on the controls window | START's box; letters from START and CONTINUE |
| `Assets/Art/UI/Menus/Controls/Key.png` | The box drawn round each key name | START's box, emptied |
| `Assets/Art/UI/Menus/Controls/Arrow.png`, `Run`, `Jump`, `Crouch`, `Pause`, `Punch` | Words and arrow of the controls window | Cut from `Controls.png` (the "PuNch" line was built from its letters) |
| `Assets/Art/UI/Menus/Lives/One.png`, `Two`, `Three`, `Times`, `Strike` | Digits, "×" and the red strike-out on the lives screen (white, tinted in Unity) | Strokes from `Controls.png`: the l of Ctrl, the C of Ctrl mirrored, the / of A/D, the arrow's shaft |
| `Assets/Art/UI/Menus/Lives/Hero.png` | The hero on the lives screen | A copy of `Hero_Idle.png` |
| `Assets/Art/Level/Checkpoint.png`, `CheckpointTick.png` | Checkpoint sign (post and board) and the tick that appears on it | The l of Ctrl as the post, START's box (taller) as the board, two slashes as the tick |
| `Assets/Art/UI/Alphabet/A.png` … `Z.png`, `0.png` … `9.png`, `Slash.png` | The hand-drawn capitals used for key names (key boxes, the start wall) and speech bubbles; white, tinted in Unity; capitals 200 px tall | Cut from the menu lettering (START, CONTINUE, RESTART, QUIT, EXIT, You Won, You Lost the Game, the stats labels): A C D E G H I L M N O Q R S T U W X Y. Built from those strokes: B (P with a second bowl), F (E), J (U), K (L's stem and half the X), P (R), V (top of the Y), Z and the digits (the "=" bars, a W stroke, C and O pieces). The slash is from `Controls.png` |
| `Assets/Art/UI/Alphabet/Period.png`, `Comma`, `Apostrophe`, `Question`, `Exclamation`, `Dash`, `ParenLeft`, `ParenRight` | Punctuation for the speech bubbles (white, 200 px capitals like the letters; the comma hangs below the line) | Painted in code with a dry brush matching the letters' stroke weight |
| `Assets/Art/UI/Dialogue/Bubble.png`, `Tail.png` | The calm speech bubble (9-sliced, border 92 px) and its tail (pivot at the tip, drawn leaning left) | Drawn in code in the menus' dry-brush ink: rough black outline, off-white paper, a thinner second line under the bottom and right edges like the START box |
| `Assets/Art/UI/Dialogue/Shout.png`, `ShoutTail.png` | The shout bubble (9-sliced with tiled edges: corners 140 px, one 168 px period of spikes per edge) and its long spike | Same ink; keep the corner and period sizes (or change the constants at the top of `SpeechBubble`) |
| `Assets/Art/UI/Dialogue/Enter.png`, `NameTag.png` | The little Enter key on a bubble's corner, and the box the speaker's name is written in (9-sliced, border 44 px) | Same ink, in the START box's style |
| `Assets/Art/Level/StartWall/StartWall.png` | The brick wall at the start of the street (5 x 4.6 units, 160 px per unit) | Drawn in the street props' style: thin wobbly ink lines, flat muted fills, darker edge strips, a few hatch marks, a concrete cap like the power box's |
| `Assets/Art/Level/StartWall/Run.png`, `Jump`, `Crouch`, `Punch`, `Pause`, `Arrow` | The painted words and arrow on the start wall | White copies of `UI/Menus/Controls/` |

Also still wanted: a hand-drawn font for the longer texts (the stats use Unity's default
font), a full hand-drawn alphabet and digits 0–9 to replace the stand-in one, and, for the enemies, wind-up or lunge poses for Rat1 and Rat3 and a
"gun raised high" pose for Rat2 (their attacks currently reuse the existing frames plus squash and
a tilt). The Checkpoint sound is the Heart's chime for now. For the Rat King: a tired / slumped pose (the tired state squashes his standing drawing), a vomit blob and a puddle drawing (now the puff tinted green, `VomitBlob` / `VomitPuddle` prefabs), and a roar sound and a "blocked punch" sound (now KingDefeated and Land pitched down, the Roar and Blocked entries in `Sfx`).

## Rules

- Everyone uses exactly editor 6000.6.5f1 (`ProjectSettings/ProjectVersion.txt`).
- Scripts go in `Assets/Scripts/`, grouped by feature (`Player/`, `Camera/`, ...), in the
  `NoRegRats` namespace (set as the root namespace in Project Settings > Editor).
- Don't edit `.meta` files by hand. Unity generates them, and each one must stay next to its
  asset. Move or rename assets inside the Unity editor so their `.meta` files follow. Always
  commit an asset together with its `.meta`.
- Change scenes and prefabs in the Unity editor (or through editor scripts), not by hand-editing
  their YAML. Only one person should edit a given scene at a time.
- `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/` and the generated `.csproj`/`.slnx` files
  are regenerated by Unity and ignored by git. Don't edit or commit them.
- Commits must be authored only by the person committing. Never add a `Co-Authored-By` line or
  any other Claude attribution to commit messages or PR descriptions.
- Use `[SerializeField] private` fields with `[Tooltip]`s for designer-tunable values instead of
  public fields or hard-coded numbers.

## Tech

- Universal Render Pipeline with the 2D Renderer. Sprites are lit by 2D lights, so every scene
  needs a Global Light 2D.
- Input System package only. Actions live in `Assets/Settings/InputSystem_Actions.inputactions`
  and are the project-wide actions, read through `InputSystem.actions`
  (e.g. `InputSystem.actions.FindAction("Player/Jump")`). Player map: Move (A / D, left stick),
  Jump (Space / gamepad South), Attack (K / left mouse / gamepad West), Crouch (S / gamepad East),
  Skate (L Shift / gamepad right shoulder), Eat (E / gamepad left shoulder), Interact, Previous,
  Next, Look. Sprint and Interact still exist in the asset (with Left Shift and E among their keys) but nothing reads them (the hero
  has one move speed). UI map: the template's actions plus Pause (Esc / gamepad Start); it stays
  on while menus switch the Player map off. Each control has exactly two keyboard keys (slot 0
  and slot 1), and both are the player's to change (`KeyBindings`, see "UI"); the asset holds the
  defaults: Run left A / Left arrow, Run right D / Right arrow (Move has two 2D-vector composites,
  "Keyboard" and "Keyboard 2", each with only left and right parts), Jump Space / Up arrow, Crouch
  S / Down arrow, Punch (Attack) K / Right Ctrl, Pause Esc / P, Skate L Shift / R Shift, Eat E / "/". `KeyBindings` finds a control's
  keys by order (its action's first and second keyboard binding), so keep exactly two keyboard
  bindings on Move left / right, Jump, Attack, Crouch, Skate, Eat and Pause, and add a third only together with
  raising `KeyBindings.SlotCount` and a third column of key boxes.

## Layout

| Path | Contents |
|---|---|
| `Assets/Scenes/Level1.unity` | The prototype level (first in Build Settings): street → subway station → shaft → sewers → boss arena. See "Level1" below |
| `Assets/Scenes/MovementTest.unity` | Sandbox: ground, platforms, pushable crates, a tall block, a low ceiling, a crawl tunnel, one test rat of each type ("Test Rat", "Test Red-cap", "Test Jacket"). Second in Build Settings |
| `Assets/Prefabs/Level/` | Level pieces: `Checkpoint` (the checkpoint sign; see Level1), `Block` (dark ink rectangle, scale it), `Crate` (pushable), `TrainCar`, `StoneBridge`, `BrickLedge`, `ACUnit`, `Pipe`, `ScaffoldBar` (art with colliders on the solid part), `Sign_Sewers`, `Sign_Subway` (no collider), `Gate` (tiled bars + `SlidingGate`), `Turtle` (the sewer easter egg: the artist's turtle with the red headband, no collider, no lines) |
| `Assets/Prefabs/Level/Street/` | The team's street art as prefabs: `Sidewalk` (slab; swap its sprite between Ground1–4), `Road`, `SidewalkChunk_Small` / `_Pipe` / `_Double` / `_Wide` (floating platforms), `FireHydrant`, `PowerBox` (solid props), `Dumpster` (pushable). Pivots sit on the walking line or base, so place them by where you stand |
| `Assets/Prefabs/Level/Sewers/` | The artist's Level3 sewer pieces (made by `ReskinSetup`): `SewerFloor` (plank slab, no collider, pivot on the walking line), `SewerTile_Single` / `_Double` / `_Triple` (floating tiles, 0.9 / 1.55 / 2.2 wide, a thin collider under the walking line), `Crate` (1.3 tall) and `GasCan` (solid), `Barrel` (decoration) |
| `Assets/Prefabs/Level/Subway/` | The team's subway ("Level 2") art as prefabs: `Platform` (the tiled platform floor, no collider), `PlatformTile_Single` / `_Double` / `_Triple` (floating platforms), `FireExtinguisher`, `WetFloorSign`, `RecycleBins`, `PhoneBooth` (solid props). Pivots on the walking line or base, as for the street |
| `Assets/Prefabs/Player.prefab` | The player |
| `Assets/Prefabs/Combat/` | `PaperBall` (the old shot, unused since the hero punches), `Trash` (the Rat King's bin, the artist's drawn bin), `StompWave`, `StompDust`, `VomitBlob`, `VomitPuddle` (the Rat King's stomp and vomit, made by `RatKingSetup`) |
| `Assets/Prefabs/Enemies/` | `Rat1` (the chain rat, the regular rat: 3 HP, bite 1, speed 1.8), `Rat3` (the jacket machete rat: 4 HP, bite 2, speed 1.3), `Rat_Gunner` (the gun rat, Rat2: 3 HP, bite 2, bullet 2, shoots), `RatKing` (24 HP in two phases, bite 2, bin / stomp / vomit 1) |
| `Assets/Prefabs/Items/` | `Heart` (dropped by the Rat King, with a sparkle), `Knuckles`, `Skateboard`, `Cheese` (`ItemPickup`s, made by `ItemSetup`) |
| `Assets/Scripts/Player/` | `PlayerMovement`, `HeroAnimator`, `PlayerHealth`, `PlayerPunch`, `HeroEffects`, `CheeseEater` |
| `Assets/Scripts/Combat/` | `Health`, `DamageFlash`, `Projectile`, `ContactDamage` |
| `Assets/Scripts/Enemies/` | `RatEnemy`, `RatFighter` (a rat's attacks), `RatAnimator`, `RatShooter`, `EnemyBullet`, `RatKing`, `TrashProjectile`, `StompWave`, `VomitBlob`, `VomitPuddle` |
| `Assets/Scripts/Items/` | `HeartPickup`, `ItemPickup` (knuckles, skateboard, cheese) |
| `Assets/Scripts/Level/` | `GameSession` (lives, what survives a death, the last checkpoint, the win or loss, run time), `Checkpoint`, `ParallaxBackground`, `BossArena`, `SlidingGate`, `LevelExit`, `SpeechTrigger`, `Conversation` (lines said in turn in the speech bubble, game frozen, Enter to go on), `ConversationTrigger`, `ToxicPit` (the sewers' toxic gap), `ParallaxLayers` (drawings that drift with the camera from a fixed point: the station's and the sewers' backdrops) |
| `Assets/Scripts/UI/` | `ScreenFader` (fade out, reload the level, fade in), `BossHealthBar`, `HeartsDisplay`, `LivesScreen` (the full-screen lives count), `DrawnAlphabet` and `DrawnText` (the hand-drawn capitals), `SpeechBubble` (the drawn speech bubble, see "Dialogue"), `TitleMenu`, `PauseMenu`, `WinScreen`, `LoseScreen`, `MenuButtonFeedback`, `GamePause` (freeze behind menus), `KeyBindings` (the player's keys: change, save, reset), `KeyButton` (one key box on the controls window), `ControlsSheet` (the controls window: prompt, Reset), `CheeseDisplay` (the cheese count under the lives count), `PauseStats` (the pause screen's stats strip), `IntroComic` (the story intro, see "UI"), `PaperCover` (a four-cornered patch of blank paper over part of a picture: the intro's hidden panels) |
| `Assets/Art/` | Drawn art. `Hero/`: `Hero_Idle.png`, `Hero_Run_1..8.png`, `Hero_Punch_1.png` (guard) and `Hero_Punch_2.png` (arm out), and `Hero_Hurt.png` (originals at full size; imported capped at 512 px). `Rats/Rat1/`, `Rats/Rat2/` and `Rats/Rat3/` (jacket machete rat, `Rat3_Anim_1..5`, `Rat3_Standing`, `Rat3_Hit`): the team artist's chain rat (`Rat1_Anim_1..8`, `Rat1_Standing`, `Rat1_Hit`) and gun rat (`Rat2_Standing`, `Rat2_Shoot_1..4`, `Rat2_Hit`, `Bullet`); both drawn facing left, full-size originals (imported capped at 512 px; Rat1 is 1.8 units tall on its canvas and Rat2 1.65, feet on the origin). `Rats/`: `Rat_Plain.png`, `Rat_RedCap.png`, `Rat_Jacket.png`, cut out of the paper-prototype sketch photos (placeholders; replace with same-named PNGs), and `RatKing.png` (the artist's King standing; no longer shown, the frames below replace it). `Rats/RatKing/`: the King's animations (`Stomp_01..10`, `Bin_01..08`, `ThrowUp_01..17`) and `TrashBin.png`, see `RatKing` under "Combat and enemies". `Effects/`: `StompDust_1..6`, the artist's dust cloud for the stomp. `Items/`: `Heart.png` (the artist's drawn heart), `BrassKnuckles.png`, `Skateboard.png`, `SkateboardSide.png` (the board turned on its side, for under the hero's feet), `Cheese.png`, `Sparkle1.png` / `Sparkle2.png` (the artist's items, trimmed and scaled to 300–400 px). `Sewers/ToxicWater.png` (Level3's toxic water strip, for the skateboard gap). `Sewers/Background/`: `Wall.png`, `Pillars.png`, `Heaps.png`, `Pipes.png`, the artist's Level3 backdrop layers, each opt1 and opt2 side by side (10650 x 2080, padded at the top so the import's shrink to 4096 x 800 can be compressed). `NPCs/Turtle.png`: the artist's turtle (trimmed, imported 1.3 units tall, feet at the pivot; the drawing looks left, so the prefab mirrors it). `Placeholder/`: `PaperBall.png`, `Trash.png`, `Bars.png` (tiles vertically, 1 x 4 units), `Puff.png` (scribble puff, 1 unit). `Level/`: level pieces cut out of the sketch photos (the train car is one drawn end mirrored; the two signs were redrawn because their light grey can't be separated from the grid), and `Checkpoint.png` / `CheckpointTick.png` (stand-ins, see "Stand-in art"; imported at full size, not capped at 512). `Street/`: the team artist's street pieces (Ground1–4 sidewalk slabs, Street road strip, Tile1/1_2/2/3 floating sidewalk chunks, FireHydrant, GarbageBin, PowerBox), sized from their mockup. `Background/GraphPaper.png`: generated, tiles at 1 cell = 1 unit. `Background/Resources/`: `City1_*.png` / `City2_*.png`, the team's two skylines (redrawn with windows, doors and chimney smoke; 2400 x 975) split into `Far`, `Mid` and `Near` layers with transparent backgrounds (replace with same-named PNGs). `Subway/`: the team artist's subway pieces (Ground platform floor, Tile1–3 floating tiles, FireExtinguisher, WetFloorSign, RecycleBin, PhoneBooth), sized from their mockup; `Subway/Background/` the station backdrop (`Paper`, `Graffiti`, `Train`, `Arches`, the artist's updated drawings); `UI/`: `HeartFull.png` / `HeartEmpty.png` (made from the Heart cut-out), `SpeechBubble.png` (the old plain bubble, no longer used); `UI/Dialogue/` (the speech bubbles, stand-ins: see "Stand-in art" and "Dialogue"); `UI/Intro/Slide1..8.png` (the artist's story pages, 3508 x 2480, imported full size with mipmaps and no alpha: about 46 MB in the build); `UI/Menus/`: the team's menu drawings, cut from their mockups: `Title/` (Title, Start, Continue, Exit, Character, and `Controls.png`, made from CONTINUE's box and letters cut from START and CONTINUE, the L being CONTINUE's E without two arms), `Window.png` (the frame shared by pause / won / lost / controls), `Restart.png`, `Quit.png`, `Controls.png` (the artist's controls sheet; its last line, "SPACE → Punch", is built from letters cut from the other four; no longer shown whole, its words were cut into `Controls/`), `Lives/` (the lives screen: `Hero.png`, a copy of `Hero_Idle` at UI size; `One`, `Two`, `Three`, `Times`, `Strike` built from the controls sheet's strokes: the "l" of Ctrl, the C of Ctrl mirrored, the "/" of A/D and the arrow's shaft; white so Unity can tint them; replace with same-named drawings), `Controls/` (the controls window's pieces: `Arrow`, `Run`, `Jump`, `Crouch`, `Punch`, `Pause` cut from `Controls.png`; `Key.png`, the START box emptied, stretched round each key name (its frame is the sprite border); `Reset.png` and `Return.png` in the START box, from START's and CONTINUE's letters), `PauseButton.png` (stand-in for the in-game pause button), `Paused/Continue.png`, `YouWon/` (YouWon, Stats labels, PlayAgain, Quit), `YouLost/YouLost.png`. `Fonts/` (not there yet): put the hand-drawn font here; see "UI" |
| `Assets/Scripts/Analytics/` | `RunLog` (a JSON file per run for playtests and the showcase, see "Analytics") |
| `Analytics/` (project folder, not in Assets) | `MakeReport.ps1` (turns run logs into an HTML report with graphs), `Survey.md` (the showcase survey questions), `PlaytestObservation.md` (the sheet for watching a new player try the build) |
| `Assets/Scripts/Objects/` | `PushableBox` |
| `Assets/Scripts/Effects/` | `PuffSpawner` (pooled dust / paper-scrap puffs), `Sfx` (sound effects), `Music` (menu, level and boss tracks), `SpriteFlipbook` (steps a sprite through drawn frames, once or looped), `Sparkle` (the drawn sparkle behind pickups) |
| `Assets/Scripts/Camera/` | `CameraFollow2D` (on the Main Camera) |
| `Assets/Sprites/Placeholder/` | Generated stand-in art (crate, white square used for platforms) |
| `Assets/Physics/` | `NoFriction.physicsMaterial2D` (on the player so it never sticks to walls) |
| `Assets/Audio/` | `SFX/` (sound effects), `Music/` (menu, level and boss loops; `Music/Battle/` the battle loops, #1 the boss track), `CREDITS.md` (where each file came from) |
| `Assets/Editor/` | Editor-only scripts. `ArtImportSettings` (first-import sprite settings for `Assets/Art/`, and a warning for pictures whose sizes aren't multiples of 4), `HeroSetup` (Tools > NoRegRats > Set Up Hero Sprite: the hero frames' pivots and the HeroAnimator's idle, run, punch and hurt frames), `CombatSetup` (Tools > NoRegRats > Set Up Combat: sprite sizes, PaperBall and rat prefabs if missing (stats in its `RatTypes` table), the Player's combat components, the test rats), `MovementTestSetup` (Tools > NoRegRats > Set Up Push And Crouch Test), `Level1Builder` (Tools > NoRegRats > Build Level1: creates missing level-piece prefabs and builds Level1 only if it doesn't exist; never overwrites it), `BossArenaSetup` (Tools > NoRegRats > Set Up Boss Arena: boss prefabs if missing, and the fight added to Level1's arena if not there yet), `HudSetup` (Tools > NoRegRats > Set Up HUD: Level1's UI and EventSystem if not there yet), `PolishSetup` (Tools > NoRegRats > Set Up Effects And Audio: HeroEffects on the Player, "Effects" and "Audio" objects in both scenes if missing), `StreetDressing` (Tools > NoRegRats > Dress Level1 Street: street prefabs if missing, and Level1's first section dressed with them if not already), `PunchSetup` (Tools > NoRegRats > Set Up Punching: PlayerPunch on the Player instead of the old shooter, the Rat King's stop distance), `MenuSetup` (Tools > NoRegRats > Set Up Menus: the drawn title / pause / won / lost screens, the title's Controls button and Controls screen, the key boxes in the controls windows, the full-screen lives count and the lives count under the hearts, the hearts made 1.6x bigger (removing the old "Lives: 3" label), the HUD pause button (and removes the old corner controls card), replacing the old plain menus if the drawn ones aren't there and the old fixed picture of the controls with key boxes, and rebuilding controls windows in an older layout (one key box per control, the arrow between the keys and the word, or no Skate row) as they are now, the pause screen's stats strip, and removes the title's old "Playtest data" link), `SubwaySetup` (Tools > NoRegRats > Build Subway Station: subway prefabs if missing, and the station added between the street and the sewers if not there yet, moving everything after it right by 56), `EnemyAttackSetup` (Tools > NoRegRats > Set Up Enemy Attacks: RatFighter on Rat1 and Rat3 with their frames and attack settings if it isn't there, and their standing frames), `CheckpointSetup` (Tools > NoRegRats > Set Up Checkpoints: the Checkpoint prefab if missing, the four checkpoints under Level1's `Level/Checkpoints` if not there yet, the Checkpoint sound), `AlphabetSetup` (makes `Assets/Art/UI/Alphabet/Alphabet.asset` from the glyph pictures; used by MenuSetup, StartWallSetup and DialogueSetup), `StartWallSetup` (Tools > NoRegRats > Build Start Wall: the brick wall with the painted controls at the start of the street if it isn't there, removes the old corner controls card, gives the menus' key boxes the drawn capitals, moves the first checkpoint sign past the hero's start), `DialogueSetup` (Tools > NoRegRats > Set Up Dialogue: the drawn speech bubbles on the HUD's `Speech` in place of the old plain one, the punctuation in the drawn alphabet, removes the old SUBWAY joke sign at the start (hidden behind the start wall) and its line, and adds Level1's two conversations if they aren't there yet: `Level/Subway/Cheese Rant` and the Rat King's under `Level/Arena/Boss Arena`; each run puts its `RantLines` / `KingLines` into them, replacing the lines they had, so edit the lines there or on the `Conversation` in Level1, not both), `SewerTurtleSetup` (Tools > NoRegRats > Add Sewer Turtle: the sewers' `Left Wall` widened to end at x 115.5, narrowing the empty floor at the bottom of the shaft, and the `Turtle` prefab (made if missing) standing there at x 116.75 if it isn't there yet), `LevelPolishSetup` (Tools > NoRegRats > Polish Level1 Floors And Landing: the longer landing after the skateboard gap with its crate divider, the floor masks, the one canal, the station pit's track bed; each part only once), `ReskinSetup` (Tools > NoRegRats > Reskin Sewers And Station: import settings for `Assets/Art/Sewers/` and `Assets/Art/Subway/Background/`, the sewer prefabs if missing, and in Level1 each only if not there yet: the sewers' plank floor and the toxic water under it, the drawn tiles in place of the AC units and brick ledges, the crate, gas can and barrel, and the station's backdrop), `BuildTool` (Tools > NoRegRats > Build Windows: the Windows build and its zip, see "Building the game"), `RatKingSetup` (Tools > NoRegRats > Set Up Rat King Attacks: import settings for the King's frames, the drawn bin and the stomp dust (capped at 1024 / 512 px), the StompWave / StompDust / VomitBlob / VomitPuddle prefabs if missing, the RatKing prefab's frames, attacks, prompt pieces and 24 HP if it hasn't got its frames yet, the drawn bin on the Trash prefab, the Blocked and Roar sounds in both scenes, and Level1's arena camera spot lowered to y -15.8), `ItemSetup` (Tools > NoRegRats > Set Up Items: import settings for the item drawings, the Knuckles / Skateboard / Cheese prefabs and the Heart's sparkle if missing, the Player's `CheeseEater` and its `Visual/Skateboard`, and in Level1, each only if not there yet: the knuckles pit in the station, the toxic skateboard gap in the sewers, the five cheeses, the HUD's `Cheese Count`), `SewerBackdropSetup` (Tools > NoRegRats > Set Up Sewer Backdrop: import settings for `Assets/Art/Sewers/Background/` (4096 px max), and the sewers' parallax backdrop in Level1 if it isn't there), `StationClimbSetup` (Tools > NoRegRats > Fill Station Pit And Add Climb: the station's knuckles pit filled in (the floor, its drawings and their mask run on; the pit's pieces switched off) and the `Knuckles Climb` built in its place with the knuckles at the top, the gun rat on it and the machete rat under it, if the climb isn't there yet), `ShaftHoleSetup` (Tools > NoRegRats > Darken Sewer Shaft: the shaft's hole from the station down to the sewers' backdrop, x 118–122, y -8 to -10, painted dark like the rock, if it isn't there yet), `ExitHintSetup` (Tools > NoRegRats > Add Exit Hint: "EXIT" in the drawn capitals and the start wall's arrow chalked left of the arena's exit, switched off, and hooked to `BossArena`'s `exitHint`, if it isn't there yet), `IntroSetup` (Tools > NoRegRats > Set Up Intro: import settings for the story pages, the HUD's `Intro` if it isn't there, and each run puts the pages, the camera framings (`Views`) and the panel covers (`Covers`) into it), `PaintedRows` (paints controls onto the level as on the start wall: the player's keys in the drawn capitals, the arrow and the word; shared by `StartWallSetup` and `StreetPolishSetup`), `StreetPolishSetup` (Tools > NoRegRats > Polish Street, Guides And Skyline: in Level1, each only if not there yet: the road strip under the sidewalk, the painted guides on the dumpster and over the crouch gap, the two optional climbs and their cheeses, the knuckles pit's step drawn as a concrete ledge; and each time the skyline's `skylineWidth` and `skylineBottom`) |
| `Assets/Settings/` | URP / 2D renderer assets, input actions (from the template) |

## Player

- `PlayerMovement` (on the Player root, with Rigidbody2D + CapsuleCollider2D 0.55 x 1.8):
  input is read in `Update`, physics applied in `FixedUpdate` by setting `linearVelocity`.
  Runs at one speed (`moveSpeed`, 6), on the ground and in the air. Jump height
  is set in world units; falling uses extra gravity, releasing Jump early cuts the jump short,
  and coyote time plus a jump buffer make jumps forgiving. Ground detection is
  `Rigidbody2D.IsTouching` with a normal-angle `ContactFilter2D`, so no ground layer is needed.
  Crouch (ground only) shrinks the capsule from the top to `crouchHeight` and slows the player;
  it stays crouched under a low ceiling until there is headroom (an upward `Collider2D.Cast`).
  Walking on the ground into a `PushableBox` (found with a short `Rigidbody2D.Cast` ahead) pushes
  it: the player is capped at the box's `PushSpeed` and the box is given the player's velocity.
  `IsGrounded`, `IsCrouching`, `IsPushing`, `FacingDirection`, `Velocity` and the speeds are public.
- `PushableBox` (on a crate, needs a dynamic Rigidbody2D with frozen rotation): only exposes
  `PushSpeed` and `Push`. Ground friction stops it when let go; boxes on top ride along.
- `HeroAnimator` (on the `Visual` child, a SpriteRenderer placed at the bottom of the collider)
  shows the drawn frames: the 8-frame run cycle advanced by distance travelled (`runCycleDistance`),
  the standing frame with a breathing squash, and one run frame in the air. A punch plays the drawn
  punch as in the artist's animation (guard 0.05 s, arm out 0.1 s, guard 0.05 s; each drawing
  shows for at least one frame even if the game hitches), and a hit shows the drawn hurt pose for
  `hurtTime` (0.35 s) and while dead. After a combo (`CatchBreath`), standing still shows the
  guard drawing, a little lowered and panting, until the hero can punch again. The hurt pose wins over a punch, and both go over running,
  jumping and standing. Animations that aren't drawn yet are faked with squash and stretch (stretch rising, squash falling, snap-and-spring on
  take-off and landing, a squashed figure while crouching, a forward lean while pushing). It faces
  left by mirroring `Visual`'s scale. Sprites must have their pivot at the feet; run
  Tools > NoRegRats > Set Up Hero Sprite after replacing the hero frames.
- Sprite scale: art in `Assets/Art/` imports at 870 pixels per unit, the hero's drawing scale
  (1570 px tall = 1.8 units). Cut-outs from photos are smaller, so CombatSetup sizes them by
  height instead (rat 1.15 units, paper ball 0.35).
- `PlayerPunch`: Attack (K by default) punches bare-handed every 0.3 s, in combos of 3
  (`comboLength`): the third punch knocks what it hits 1.8x further (`finisherKnockback`) with a
  bigger shake and puff, then the hero can't punch for 0.7 s (`recoveryTime`), so mashing can't
  stun-lock rats (their stun is 0.25 s) and they get to bite back. A gap of more than 0.6 s
  (`comboGap`) between punches starts the count again, so spaced punches never tire the hero.
  Misses count. Each punch: everything with a `Health` in a
  box `reach` (0.9) deep in front of the hero's collider, at fist height (low enough for rats),
  takes `damage` (1). Every punch calls `HeroAnimator.Punch` (the drawn punch). A miss puffs at
  the drawn fist (`drawnFist`) and plays Punch; a hit puffs where the fist meets what it hit and
  plays Hit with a tiny camera shake. The hit box reaches past the drawn fist so the Rat King can
  be hit from where he stops. It uses an
  overlap check, so rats, which pass through the hero, are hit too. With the brass knuckles
  (`GameSession.HasKnuckles`) a punch takes `damage` + `knucklesBonus` (1 + 1 = 2; `Damage`).
- Skateboard dash (`PlayerMovement`, once `GameSession.HasSkateboard`): Skate dashes straight
  ahead at `dashSpeed` (20) for `dashTime` (0.3 s: 6 units) with no gravity; on the ground any
  time, in the air once per jump; `dashCooldown` (0.5 s) after each; not while crouching; a
  knockback cuts it short. `IsDashing`, `Dashed` event. `HeroAnimator` shows the in-air drawing
  stretched long and low (`dashScale`) with the drawn board under the feet (`skateboard`, the
  `Visual/Skateboard` child, only on while dashing); `HeroEffects` adds a whoosh, a scrape and a
  dust trail. The jump (4.5 across) plus an air dash (6) clears the sewers' 7-unit gap; neither
  alone does.
- `CheeseEater` (on the Player): Eat eats one carried cheese (`GameSession.Cheese`, up to
  `GameSession.MaxCheese` 3) to heal `heal` (1) heart, with crumbs and the Heart chime. With full
  hearts (or no cheese) nothing is eaten: the Blocked thud and the cheese count shakes
  (`CheeseEater.Refused`). `Eat()` does the same from code.
- `PlayerHealth` reacts to the hero's `Health` (3 hearts, 1 s invulnerability): knockback through
  `PlayerMovement.Knockback` (input ignored meanwhile), and on death the controls stop and
  `GameSession.RecordDeath()` takes one of the run's 3 lives. With lives left,
  `ScreenFader.ReloadScene` fades out, reloads the level and fades in, and the lives screen shows
  the count going down. Reloading is the respawn: the hero starts at the last checkpoint reached
  (see "Checkpoints" under Level1) with full hearts, and every rat and the Rat King come back at
  full HP. With none left, `GameSession.Lose()` raises
  `GameLost` and the You Lost screen shows. Only `GameSession` survives a reload (the conversations already played, lives, death
  count, `HasHeart`, `Checkpoint`, the items: `HasKnuckles`, `HasSkateboard`, `Cheese` and which pickups were taken); with the Heart, `PlayerHealth` adds `heartBonus` to max hearts on start.
  `GameSession.StartNewRun()` clears it for a fresh run.
  `DamageFlash` tints the hero red and blinks it while invulnerable and after dying, so the last
  hit looks like any other: on death `PlayerMovement.InputLocked` only ignores the controls, and
  the hero still slows down and lands until the level fades out.

## Level1

- Built once by `Level1Builder`; from then on it's edited by hand in Unity (one person at a time).
  Objects are prefab instances grouped under `Level/Subway` (the street, despite its name),
  `Level/Subway Station`, `Level/Shaft`, `Level/Sewers`, `Level/Arena`, so pieces and whole
  sections can be moved, added or swapped in the editor.
- The first section (group `Level/Subway`) is dressed as a street by `StreetDressing`: sidewalk
  slabs over the floor `Block`, the road strip under them (`Level/Subway/Road`: removed on 15 Nov,
  put back by `StreetPolishSetup` from past the level's left edge to the SUBWAY hole at x 62, a
  little further from the camera than the sidewalk so the sidewalk stays in front), and the team's
  props as the platforms.
- The subway station (group `Level/Subway Station`, added by `SubwaySetup`) sits between the
  street and the sewers: the tiled platform floor over a rock `Floor`, a rock `Ceiling`, the
  team's subway props and floating tiles.
- Coordinates: street floor top y = 0, station floor top y = -8 (ceiling -0.5), sewer floor top
  y = -20. Route: start x 2 → small floating chunk (x 6) → power box (x 12, top 2.78, Plain rat
  on top) → hydrant → wide floating chunk (x 21, 2.9) → double chunk (x 27.5, 5.0), Red-cap below
  → crate puzzle (the big power box at x 40–43.8 is 4.2 high, above the 3.5 jump; push the
  dumpster (1.85 high) against it; the hydrant at x 31.3 stops it being pushed too far back; "D →
  PUSH" is sprayed on the dumpster) → from the box's top, optionally, the `Rooftop Hop`: sidewalk
  chunks at x 47.7 (top 6.4) and x 51.9 (top 8.6, a cheese), out of reach from anywhere but the box →
  hydrant, Plain rat → chunk with pipe (x 54, 3.0) → "SUBWAY" hole x 62–66 down into the station
  → fire extinguisher (x 70), wet-floor sign (72.5), Plain rat → recycling bins (x 82, top -6.5)
  → double tiles (x 86.5 at -5, x 91 at -3 with an extinguisher) → phone booth (x 96, top -5.35,
  jumped over), Red-cap (moved to x 93) → the knuckles climb (`Knuckles Climb`, built by
  `StationClimbSetup`), optional, over the floor, which runs on unbroken: recycling bins (x 98.4,
  top -6.5) → a long jump onto a single tile (x 102.7, top -4.4, 3.6 above the floor, so only the
  bins reach it; small, so the jump has to be stopped in the air) → a double tile (x 106, top -4.4)
  held by the gun rat (from the single tile its low shots are jumped and its high ones crouched
  under; a hit knocks the hero down to the floor) → a hop under the low ceiling (a full jump bumps
  it and still lands) onto the triple tile (x 109.6, top -2.9) with the knuckles; the machete rat
  (Rat3) walks the floor under it (x 103.5). The play-test found no other way up (floor, phone
  booth, the bins past it, bins straight to the double). It replaced the knuckles pit (the floor cut
  from x 98.3 to 109.85, crossed on three tiles, a fall costing nothing): its `Pit Bottom`, `Pit
  Step`, `Track Bed` and crossing tiles are switched off, not deleted, so the older tools don't
  build it again → wet-floor sign, bins → "SEWERS" shaft x 118–122 (the hole through the rock between the station's floor line and the sewers' backdrop is painted the rocks' dark ink, `Level/Shaft/Hole`, by `ShaftHoleSetup`: it showed bare paper; at its bottom, to the left: the sewers' left wall, x 110–115.5, and the turtle at x 116.75, an easter egg) → the skateboard (x 122.6) → the toxic gap x 124–131
  (the sewer `Floor` is cut there; the planks stop at its edges and the canal under the whole floor
  shows below a dark `Gap Recess` (the gap's own `Toxic Water` is switched off); `Toxic Pit`, a
  trigger with `ToxicPit`: falling in costs a heart and puts the hero back on the side they jumped
  from, `Left Edge` / `Right Edge`; a rat knocked in is gone; `Gap Bottom` catches anything below)
  → the landing: x 131–140 clear (no enemies where the dash lands; over it, optionally, the
  `Barrel Climb` from the artist's sewer mockup: a triple tile at x 136, top -17, with the barrel on
  it, and a double tile up to the left at x 133, top -14.2, with a cheese; a dash over the gap, never
  higher than a jump, passes under the double) → `Landing Divider`, a gas can
  (x 140.8) and two stacked crates (x 142, 2.5 high, jumped) → Rat3 and Rat1 (`Rat Thug`), placed
  at x 146.5 and 149.5 (both can be dashed past: rats don't block the hero) → crouch gap under pipes at
  x 151–157 (1.4 high, "S → Crouch" chalked on the rock above; the low brick ledge that stood in the gap is now a tile at x 148.5) → tile steps → Rat3 on a ledge → Gun rat (`Rat Gunner`, x 174) → arena x 179–201, y -20 to
  -10 → exit hole at the bottom of the arena's right wall (x 201–203, y -20 to -16) behind the
  exit grate, with the `LevelExit` trigger in it. (Everything past the gap was moved right by 11
  by `LevelPolishSetup` to make the landing; the Shaft's `Right Ground` and the sewers' `Floor
  Right of Gap` were made 11 longer.)
- Boss fight (`Level/Arena/Boss Arena`, `BossArena`): its trigger covers the arena floor past the
  entrance. On entry the `Entrance Gate` drops (`SlidingGate.Close`), the camera locks on
  `Camera Spot`; the first time in a run the Rat King's conversation plays first (see
  "Dialogue"); then the `Rat King` starts and `HUD`'s `BossHealthBar` shows, with a notch at his phase line that lights up when phase 2 starts (`SetNotch`, `Flash`). `Camera Spot` is at y -15.8, so the floor sits above the boss bar (`RatKingSetup` lowered it). Beating him drops the
  Heart (optional) and opens the `Exit Grate` (`BossArena.OnKingDefeated`), shows the chalked
  "EXIT →" left of it (`Level/Arena/Exit Hint`, off until then, by `ExitHintSetup`) and unlocks
  the camera; walking out through `LevelExit` calls `GameSession.Win()` (raises `GameSession.GameWon`) and
  stops the controls. After a death with the Heart already taken, the King stays gone and the
  exit starts open, with the hint showing.
- Start wall (`Level/Subway/Start Wall`, built by `StartWallSetup`): a brick wall from x -3.9 to
  1.1 (just right of the level's dark left edge, ending before the hero's start at x 2), its
  bottom behind the sidewalk (sorting -1; the sidewalk is 1). The controls are written on it in
  black (like the controls sheet's ink) on a world-space canvas (`Paint`, 100 canvas units to a world unit, sorting 0): per row,
  the player's keys in the hand-drawn capitals (`DrawnText`, right-aligned), the artist's arrow and
  action word; each row tilted a little as if painted by hand. `ControlsWall` repaints the keys
  when they change (Run shows both keys, "A / D"). It replaced the old controls card in the HUD's
  corner.
- Painted guides (`StreetPolishSetup`, painted by `PaintedRows` like the start wall; `ControlsWall`
  keeps the keys up to date): "D → PUSH" (the Run right key) in white spray paint across the
  dumpster's front (`Level/Subway/Dumpster/Push Paint`, a child, so it moves with the bin; sorting
  3, above the bin's 2) and "S → Crouch" in white chalk on the rock over the sewers' crouch gap
  (`Level/Sewers/Crouch Paint`, sorting 1). Playtesters missed both moves.
- Checkpoints (`Checkpoint`, under `Level/Checkpoints`): four signs, one at the start of each part:
  0 the street where the run starts (x 2.7, just past the hero's start), 1 the subway station just past where you land
  (x 66.5, y -8), 2 the bottom of the shaft into the sewers (x 121, y -20), 3 just before the arena
  gate (x 177, y -20). Walking past a sign reaches it (`GameSession.Checkpoint`; a tick pops onto
  the board with a puff and the Checkpoint sound); reaching one doesn't refill hearts. After a
  death the hero starts at the furthest one reached, just right of the sign (`respawnOffset`, so
  it isn't hidden behind them), with full hearts; the camera jumps there (`CameraFollow2D.SnapActive`); every enemy within `safeRadius`
  (8) of it is removed, so a respawn never lands next to one (only the boss checkpoint has any:
  the gun rat and the machete rat on the ledge). The sign prefab is scaled 1.4 (about 2.2
  units, board above the hero's head) and drawn in front of backgrounds, behind props and
  characters (sorting order 1, tick 2). A new run (Start, Restart, Play Again) goes
  back to checkpoint 0. Signs further along can be added by placing the prefab with the next
  `index`.
- The hero can jump 3.5 up and about 4.5 across; keep new gaps and steps within that.
- Camera (`CameraFollow2D`), calm like Hollow Knight's: it follows a focus point that only moves
  when the hero leaves a dead zone around it (`deadZoneHalfWidth` 1.5 left and right,
  `deadZoneUp` 3.8, above a full jump, and `deadZoneDown` 1). Walking inside it, turning round
  and jumping leave the view still; walking past its edge, or going too high or too low, pushes
  it along. While the hero stands on a floor the focus eases to that height (`floorSettleTime`
  0.45 s). The camera catches up with the focus over `followTime` (0.3 s), looks further down
  while the hero falls fast (`fallLookDown`), stays inside `bounds` (Level1: x -6..203,
  y -24..14), and `LockTo(center)` / `Unlock()` hold it on a spot (for the arena). There is no
  look-ahead (it swung the view on every turn).
- The sewers (dressed by `ReskinSetup` in the artist's Level3 drawings, `Assets/Art/Sewers/`):
  `Level/Sewers/Planks`, the plank slabs over the rock `Floor` (laid by `LevelPolishSetup` a little
  past x 115.5–124 and 131–203 and cut there by the floor masks); `Toxic Water Under Floor`, one
  canal of the toxic water strip along the bottom, x 110–203, under the gap too; the drawn floating tiles in place of the old AC
  units and brick ledges at the same tops (doubles at x 161 top -18.2 and x 165 top -16.2, triples
  at x 148.5 top -17.6 and x 170.35 top -14.8 with its machete rat; the old pieces are switched
  off, not deleted); a crate (x 168) and a gas can (x 166.8) on the floor before the high ledge,
  and a barrel beside the turtle. Behind it all, `Level/Sewers/Backdrop` (`ParallaxLayers`, built by
  `SewerBackdropSetup` from the artist's `lvl3_background`, in `Assets/Art/Sewers/Background/`)
  covers the paper from just under the floor (y -20.4) to the rock ceiling (10.4 tall), behind the
  sewers and the arena: the murky `Wall` (parallax 0.6), the dark `Pillars` and drips (0.45), the
  trash `Heaps` (0.3) and the bricks and `Pipes` along the top (0.2). Each picture is the artist's
  two options (opt1 and opt2) side by side, so they alternate along the sewers; each layer is a
  tiled sprite 132 wide, placed for the camera at x 156 (`referenceX`).
- Floor ends (`Level/Floor Masks`, `LevelPolishSetup`): the sidewalk, station platform and sewer
  plank drawings show only inside these SpriteMasks (their `maskInteraction` is VisibleInsideMask),
  so each floor ends in a straight edge exactly where the ground under it ends (the street at the
  SUBWAY hole x 62, the station at x 62 / 118, the sewers at 115.5 / 124 / 131)
  instead of the drawings' slanted ends hanging over holes. A new floor drawing needs the same
  mask setting and a mask over where it should show. The sidewalk runs off the level's left edge.
- Background: one tiled `GraphPaper` sprite with `ParallaxBackground` (drifts at 0.6 of the
  camera's movement, tint by depth: blue-grey subway, green-grey sewers). It must stay big
  enough to cover the view everywhere (110 x 44 units now; `SubwaySetup` moved it right by 11.2
  when the level got 56 longer, which keeps both ends covered). Above ground, `ParallaxBackground`
  covers it at runtime with a white sky and the city's `Far`, `Mid` and `Near` layers (the two
  pictures side by side, loaded from `Resources`, so none of it is in the scene). Each layer has
  its own `parallax` (0.9, 0.75, 0.55), so the nearest slides fastest. The pictures (2400 x 975,
  imported 2048 x 832) are 30 units wide with their bottom at y -0.3 (`skylineWidth`,
  `skylineBottom`, set by `StreetPolishSetup`), so the near buildings' doors stand just behind the
  sidewalk's top edge. The rock blocks hide the
  city from underground. In the station, `Level/Subway Station/Backdrop` (`ParallaxLayers`, built
  by `ReskinSetup` from the artist's `lvl2` drawings in `Assets/Art/Subway/Background/`) covers
  the paper between the floor and the ceiling: the tiled wall (`Paper.png`, parallax 0.55), the
  NOREGRATS graffiti on it (0.55), the train (0.45) and the arches in front with hanging lamps,
  light cones and cables (0.3), as in the artist's updated `lvl2_background` `opt1` mockup (the
  pictures were replaced with the updated drawings at the same sizes, so their placement stayed); each is where it was placed when the camera is at x 92 (`referenceX`).

## Combat and enemies

- `Health` is shared by everything that can be hurt: `TakeDamage(amount, sourcePosition)`,
  `Heal`, `SetMax`, `Restore`, `Kill`, and `Damaged` / `Died` / `Changed` / `Blocked` events that
  other components react to. Enemies use 0 invulnerability. `Shielded` makes hits not land (they
  raise `Blocked`; `PlayerPunch` then plays Blocked with a grey puff instead of a hit); `HoldAtZero`
  keeps it alive at 0 (Current 0, `IsDead` false) until `Kill()` or a heal: both are for the Rat King.
- `Projectile` needs a trigger collider and a Dynamic Rigidbody2D with gravity 0. It ignores its
  owner and other triggers, damages the first `Health` it touches and despawns on any solid hit.
- `RatEnemy` patrols at `walkSpeed`, turning at walls, ledges and `patrolRange`. If the wall or
  ledge it last turned at stands between it and home (a rat knocked off its perch), where it
  stands becomes home, so it patrols there instead of flipping round every step; walled in on
  both sides, it stands still. Hit = knockback and a short stun; death = shrink-and-fade poof, then the object is deactivated. Rats ignore
  collisions with the hero (`Physics2D.IgnoreCollision`); `ContactDamage` bites by distance check.
  Its drawing waddles (bob and tilt) on the `Visual` child, which is mirrored to face the
  walking direction. Rat types are the same setup with different Health / ContactDamage / speed
  / attacks. While a `RatFighter` fights, it drives the walking and facing (`Steer`) and squashes
  the drawing (`Pose`).
- `RatFighter` (on Rat1 and Rat3, added by `EnemyAttackSetup`) gives a rat real attacks. When the
  hero is within `noticeRange` and `noticeHeight` (feet to feet) it stops patrolling, faces them,
  closes in (never off a ledge) and attacks, then rests a random `restTime`. Each attack is picked
  at random by weight from `moves`: Strike, DoubleStrike (a second strike after a short wind-up),
  LungeStrike (dashes `lungeSpeed` for `lungeTime` first, so standing just out of reach isn't
  safe) and Feint (winds up, holds, doesn't strike: baits a punch). Every attack starts with a
  wind-up (`windUpTime`): the rat steps through its wind-up drawings, crouches (`windUpSquash`)
  and flashes `warningTint`, so it can be read. The strike hurts the hero once if they are within
  `reach` of the rat's front and `strikeHeight` of its feet (`damage` hearts). A punch cancels the
  attack and gives it a shorter rest. `ContactDamage` still bites on touch as before.
  `CurrentMove` says which attack is running.
- `RatAnimator` shows a rat's drawings: `standingFrame` while walking (waddled by RatEnemy), the
  frame RatFighter asks for (`ShowAttackFrame`) during an attack, and `hitFrame` when struck.
  Without a standing frame it loops `frames` all the time, as the rats did at first.
- `Rat1` (was `Rat_Thug`; replaced the plain and red-cap rats everywhere; the chain is its necklace, so it fights by hand) is a `RatEnemy` (3 HP, bite 1, speed 1.8) with a `RatAnimator` and a `RatFighter`: a claw swipe, `reach` 0.75, 1 heart, wind-up 0.35 s (`Rat1_Anim_2..5`, the claw raised), strike `Rat1_Anim_6..7`; mixes Strike 3 / DoubleStrike 2 / LungeStrike 2; notices the hero within 3. It stands in `Rat1_Standing` while walking and shows `Rat1_Hit` when hit. The drawing faces left, so the sprite has `flipX` on (RatEnemy mirrors the `Visual` child for the walking direction).
- `Rat3` (the jacket rat; replaced `Rat_Jacket`, whose prefab is now unused, as did `Rat_Plain`/`Rat_RedCap`) is a `RatEnemy` (4 HP, bite 2, speed 1.3: the old jacket rat's stats) with a `RatAnimator` and a `RatFighter`: an overhead machete slash with twice the swipe's reach (`reach` 1.6), 2 hearts, wind-up 0.45 s (`Rat3_Anim_1..3`, raising the machete), strike `Rat3_Anim_4..5`; mixes Strike 3 / DoubleStrike 2 / LungeStrike 2 / Feint 1.5; notices the hero within 4. Stands in `Rat3_Standing`. Art in `Rats/Rat3/`, faces left like Rat1.
- `Rat_Gunner` (Rat2) is a `RatShooter` (3 HP, bite 2, bullet 2 hearts): it faces the hero, and when the hero is within `sightRange` (11), within `sightHeight` (2.5) of its height and not behind a wall, raises the gun for `aimTime` (0.5 s, the warning) and fires `EnemyBullet`s (second shoot frame, `Sfx.Gunshot`), recoils, then waits `fireInterval` (1.8 s) give or take `intervalJitter` (30%). Each attack is picked by weight: a single low shot (`singleWeight` 3; the bullet flies 1 unit up: jump it), a burst of `burstCount` (3) shots `burstGap` (0.16 s) apart (`burstWeight` 2), or a high shot (`highWeight` 2): the drawing tilts up `highShotTilt` (14°) during the aim as the warning and the bullet flies `highShotLift` (0.5) higher, over a crouching hero (whose top is 1.2 up) and into a standing one: crouch under it. While the hero is within `backOffRange` (2.5) it backs away at `backOffSpeed` before it shoots again (never off a ledge or into a wall; cornered, it shoots anyway). A punch cancels the shot and staggers it. The bullet hurts only the hero, passes through rats and the King, and vanishes on walls or after its range. Tune everything in the Inspector.
- `RatKing` (drawings in `Assets/Art/Rats/RatKing/`: `Stomp_01..10`, `Bin_01..08`, `ThrowUp_01..17`,
  the artist's animations cropped and scaled so the standing drawing that starts each one is 900 px
  = 3 units at 300 px per unit, pivots at his feet; and `TrashBin.png`; set up by `RatKingSetup`,
  Tools > NoRegRats > Set Up Rat King Attacks) idles until `StartFight()`. 24 HP in two phases of
  `phaseHealth` (12). He walks toward the hero (stopping `stopDistance`, 1.7, away, just short of
  his bite, so the hero has to step in to punch), and after each rest (`restTime` 2 s) faces the
  hero and picks an attack by weight (`phase1Weights` bin 3 / stomp 2; `phase2Weights` bin 2 /
  stomp 2 / vomit 2), each played through its drawings (`frameTime` 0.09 s), which are the warning:
  - Bin throw (`binFrames`): the bin leaves his hand on `binReleaseFrame` as a `TrashProjectile` on
    an arc that lands on the hero (higher arcs for far throws). It flies through platforms, only
    hurts the hero (1 heart), and vanishes just below the hero's height if it misses.
  - Stomp (`stompFrames`): the raised foot holds three frames long (the warning), then on
    `stompImpactFrame` the dust cloud bursts (`StompDust`, the artist's 6 frames) with a shake, and
    two `StompWave`s run left and right along the floor (7 u/s, 14 units or to a wall): each hurts
    the hero once (1 heart) if their feet are within `height` (0.7) of the floor as it passes, so
    jumping clears it.
  - Throw up, phase 2 only (`vomitFrames`, the head goes back and then the mouth opens): from
    `vomitSpitFrame` `blobCount` (3) `VomitBlob`s arc to land `blobSpread` apart around the hero;
    one that lands on the hero hurts (1), and each leaves a `VomitPuddle` that hurts while stood in
    (1 heart; the hero's invulnerability makes that once a second) for 3 s.
  Phase 2 rests `phase2RestScale` (0.7) as long and walks `phase2WalkScale` (1.3) as fast. At the
  phase line he roars for `roarTime` (1.5 s): staggers back, loops the open-mouthed drawings
  (`roarFrames`), Roar sound, big shake and puff, everything he threw puffs away, the bar flashes
  (`PhaseTwo` event); meanwhile he is `Shielded` (punches are blocked). At 0 he doesn't die
  (`HoldAtZero`): he is tired, slumped and panting (no bite), with the punch key (the player's own,
  in the drawn key box and capitals) bobbing over him and a yellow bar under it running out over
  `finishWindow` (3 s). A punch that lands then is the finishing blow: slow motion (`slowMotion`,
  0.2 for 0.6 real seconds), `Health.Kill()`, his explosion. Too late, and he gets up roaring
  (`getUpTime`, shielded) with `comebackHealth` (6) and phase 2 goes on. A death in the fight
  restarts him at phase 1 (the level reloads). Bite through `ContactDamage` (2). On death:
  shrink-and-fade, the Heart drops, `Defeated` is raised, and anything he threw puffs away
  (`TrashProjectile.PuffAll`, `StompWave.ClearAll`, `VomitBlob.ClearAll`), so nothing can hurt the
  hero during the escape. The drawings face left, so `artFacesRight` is off.
- `HeartPickup` (trigger): `PlayerHealth.GainHeart()` (+1 max heart, refilled),
  `GameSession.HasHeart = true`, raises the static `Collected` event. It has the drawn sparkle
  behind it (`Sparkle`) like the items.
- `ItemPickup` (trigger; `Knuckles`, `Skateboard`, `Cheese` prefabs): the drawing (`Art` child)
  bobs in front of the artist's sparkle (`Sparkle`: two drawings swapped, turning and pulsing).
  Walking in takes it (`GameSession.TakeKnuckles` / `TakeSkateboard` / `TakeCheese`), with the
  Heart chime, a puff and a line in the speech bubble over the hero saying what it does and which
  key uses it (the player's own key). Each has an `id`; a taken one stays gone after a death
  (`GameSession.WasTaken`). Cheese is left lying (with "My pockets are full of cheese.") when the
  hero carries 3. Level1's seven cheeses (under `Level/Cheese`): street x 8.5, on the double
  chunk (x 27.5) and at the top of the rooftop hop (x 51.9, `cheese_street_3`), station x 79.2 and
  on the upper double tile (x 90.6, the side reward), sewers on the barrel climb's upper tile
  (x 133, `cheese_sewers_2`) and on the second tile step (x 165). `ItemSetup` places the first
  five, `StreetPolishSetup` the other two.

## UI

- Level1's `HUD` canvas (screen-space overlay, scales from 1920 x 1080; built by `HudSetup`):
  `Hearts` (top left, `HeartsDisplay`: one icon per max heart, "+1 heart!" when the max rises;
  the whole group is scaled 1.6x by `MenuSetup`), `Lives Count` and `Cheese Count` (`CheeseDisplay`: the drawn cheese, "×" and the number carried; hidden with none; pops on a change, shakes when Eat does nothing; built by `ItemSetup`) under the hearts (the lives one: "×" and the number of lives
  left, made from the lives screen's drawings, red on the last life; kept up to date by
  `LivesScreen`; the "+1 heart!" popup sits under them; the hearts are the artist's drawn heart, `HeartFull.png`, and the same drawing greyed and faded, `HeartEmpty.png`),
  `Boss Bar` (bottom centre, `BossHealthBar`), `Speech`
  (`SpeechBubble`, see "Dialogue"), and the
  `Title Menu`, `Pause Menu`, `Win Screen`, `Lose Screen` panels (components on the HUD root),
  `Lives Screen` (`LivesScreen`, see below) and `Pause Button` (top-right, opens the pause menu
  during play). The controls are shown on the brick wall at the start of the street (see "Start
  wall" under Level1), not on the HUD. An `EventSystem`
  with `InputSystemUIInputModule` (project-wide UI actions) drives the buttons. The HUD has no
  `GraphicRaycaster` in the scene, so `TitleMenu` adds one at runtime; without it the mouse can't
  reach any menu. Test menus with real clicks, not by calling `onClick` from code.
- There is no goal text: the "Goal: …" line at the top of the screen (`GoalText`, with the
  `Sewers Goal` trigger, `BossArena`'s goals and the checkpoints' respawn goals) was removed.
- One-liners (`SpeechBubble.Say`, gone after a few seconds, game not frozen): `SpeechTrigger`
  makes anything say one when the hero walks into its trigger. None in Level1 now: the start's
  SUBWAY joke sign (hidden behind the start wall) was removed with its line, and the Rat King no
  longer says anything when he's beaten. Conversations: see "Dialogue".

## Dialogue

- `SpeechBubble` (HUD `Speech`, set up by `DialogueSetup`) draws one bubble at a time in the
  artist's ink style (art in `Assets/Art/UI/Dialogue/`, see "Stand-in art"): the smooth bubble
  for calm lines, the spiky one for shouts, the tail pointing just over the speaker's head, the
  speaker's name on a little tag over the top-left corner. Text is written in the drawn capitals
  (`DrawnAlphabet`, lower case shown as capitals; ’ “ ” … — are turned into ' . -; anything else it
  can't draw is written in the plain font), wrapped at `maxTextWidth` (640 canvas units) and split
  into pages of `maxLines` (4). Letters pop in one by one (`lettersPerSecond`). The bubble sizes
  itself to the text (the shout in whole spike periods), hangs to one side of the speaker's head
  and stays on screen. It builds its pieces at runtime and runs on unscaled time.
- `Conversation`: `speakers` (name on the tag, who, the tail's height above them, which side the
  bubble hangs) and `lines` (speaker, text, shout). `Play()` freezes the game (`GamePause`); in a
  conversation the drawn Enter key bobs on the bubble's bottom-right corner once the page is
  written out. Enter (or keypad Enter, or gamepad South) writes the page out at once if it's still
  appearing, otherwise goes on to the next page or line (Enter isn't a changeable key). Each
  conversation has an `id`; once played it's remembered for the run (`GameSession.HasSeen`), so a
  death doesn't replay it; a new run clears that. While one plays the pause key does nothing.
- `ConversationTrigger` plays one when the hero enters (or is in) its trigger.
- Level1's conversations (built by `DialogueSetup`; text editable on each `Conversation`):
  - `Level/Subway/Cheese Rant`: Jeremy, at x 5 (a few steps from the start, before the low
    floating chunk, the rat on the power box in view; the trigger is 14 tall so it fires whether
    he walks, jumps or stands on something). Seven bubbles: "THAT HAIRY ARMENIAN KID IS EATING
    MY CHEESE" (shout), "oh wait…", "They are more into kebabs", "THAT RAT IS EATING MY CHEESE"
    (shout), "MY…" (shout), "...CHEESE…" (shout), "I'M DONE WITH THIS FILTHY RATS STEALING EVERYTHING. IT'S TIME
    FOR THEM TO PAY" (shout); the bubble hangs to his left, clear of the rat.
  - `Level/Arena/Boss Arena/Rat King Conversation` (`BossArena`'s `intro`): on entering the arena
    the gate drops and the camera locks; the hero stands still for `introDelay` (0.9 s), then the
    conversation plays: the King's pizza-courier complaint and "Uhhhhh whatever. Amateurs", Jeremy's
    "ARE YOU THE ONE STEALING MY CHEESE?" (shout), the "Huh? / My… cheese…? / Cheese…?" exchange,
    Jeremy's yellow-thing-with-holes line, the King's "NOT ALL RATS EAT CHEESE YOU RACIST PIECE OF
    CRAP" and "IN FACT I..." (shouts) and "Nevermind, just get out of here kid before I smack you in
    the face", and Jeremy's "NUH UH, I WILL MAKE YOU PAY FOR THIS" (shout). After that last line
    the King starts, his bar shows and the boss music begins. A second try in the same run goes
    straight into the fight.
- The menus are the team's drawings (built by `MenuSetup`), placed as in the artist's mockups.
  Each button has `MenuButtonFeedback`: it grows and tilts while selected, squashes while held,
  plays Click, and hovering selects it, so mouse and keyboard / gamepad share one highlight.
  Navigation is up / down and skips buttons that can't be used. The title's is explicit, set by
  `TitleMenu` each time it shows (Start, Continue, Controls, Exit, skipping a greyed-out
  Continue): its buttons zig-zag, and Unity's automatic navigation went back and forth between
  Continue and Exit. Any new menu whose buttons aren't in a straight column needs the same.
- Story intro (`IntroComic`, HUD `Intro`, built by `IntroSetup`): the artist's eight comic pages
  (Jeremy buys the cheese, skates home, puts it in the fridge with DO NOT TOUCH, sleeps; the next
  day only crumbs, a tail out of the window, and the chain rat eating it). It plays only on the
  title's Start (a new game; over a run in progress, after the level reloads), not on Restart,
  Play Again or Continue, before the lives screen (`LivesScreen.Start` waits while
  `IntroComic.IsPlaying`; the intro calls `LivesScreen.ShowNewRun` when it ends). The game is frozen
  and the level music plays. Each page slides in over the last, tilted a little, on the title's
  grey with a soft shadow, always whole (it creeps in a few percent while waiting). Pages
  4–8 (panels) show with the later panels under blank paper (`PaperCover`s, cut just past
  each drawn divider) that fades away panel by panel; page 6 jolts on the "?!". Enter, Space, a
  click or gamepad South goes on (a press finishes a move still going; each press counts once);
  the drawn Enter key bobs bottom right while it waits. The pause key (Esc) or the drawn SKIP
  button (top right; never selected, so Enter can't press it) skips the rest. The first page can't
  be skipped by the press on Start. At the end the lives screen starts at once underneath and the last page fades
  away over it (`fadeOutTime`), so the game never shows in between; the lives screen opens it.
  Framings and covers are 0–1 of the page from its top-left, set in `IntroSetup`'s `Views` /
  `Covers`.
- Title (`TitleMenu`): Start (a new game: the story intro, then the run), Continue, Controls, Exit (closes the game). Shown on
  launch, after Quit on the pause screen (over the frozen run; Continue goes back into it), and
  after Quit on You Won / You Lost (the level is reloaded fresh behind it). Continue is greyed out
  when there's no run to go back to. Not shown after deaths or restarts. Controls opens the
  `Controls Screen` (the controls window and Return) over the title; Return or the pause key
  closes it.
- Changing keys (`KeyBindings`, `KeyButton`, `ControlsSheet`): the controls window (title's
  Controls screen and beside the pause menu) has a row per control (Run left, Run right, Jump,
  Crouch, Punch, Skate, Eat, Pause), read like a settings list: the artist's drawn word on the left ("Run" followed by LEFT / RIGHT in the drawn capitals for the two Run rows; SKATE and EAT written whole in the drawn capitals, as there are no drawn words for them; no arrows), then
  with two drawn key boxes: the first key and the second (A / Left, D / Right, Space / Up,
  S / Down, K / R Ctrl, L Shift / R Shift, E / "/", Esc / P by default). `ControlsSheet` orders its keyboard navigation by the rows' heights on screen, not the `Control` list (Skate and Eat were added at its end, as key boxes save it by number). `KeyButton`'s `slot` says which key a box shows.
  Clicking a box (or Enter / Space on it) shows "?" and "Press a key"; the next keyboard key
  becomes that key. Esc cancels (for the Pause keys, which may be set to Esc, a click cancels
  instead). A key that another control, or the other slot, already has swaps the two. Reset puts
  the defaults back. The start wall shows only the first keys.
- The controls window's keyboard / gamepad navigation is explicit, set at runtime by
  `ControlsSheet` (never Unity's automatic navigation, which used to find the title's buttons
  hidden under the Controls screen: Down from the last button selected the hidden Exit and Enter
  quit the game). Up / down go row to row in the same column, left / right between a row's two
  boxes; down from the last row is Reset, then the button the window's owner gave it with
  `SetNeighbours` (the title's Return); left from the first column is the button beside it (the
  pause menu's Continue). The pause menu's Continue / Restart / Quit go right into the first key
  box. Opening the title's Controls screen selects the first key box. Keys are saved in PlayerPrefs
  (`NoRegRats.KeyBindings`, binding overrides on the project-wide actions) and loaded before the
  first scene; mouse and gamepad bindings never change. Menus ignore a key for 0.25 s after it
  was picked, so choosing Esc or Space doesn't also close a menu or press a button. Key names come
  from the Input System and are shortened ("L Shift", "Esc", "Up"); each box widens to fit. They
  are written in the hand-drawn capitals (`DrawnText` with the `DrawnAlphabet` at
  `Assets/Art/UI/Alphabet/Alphabet.asset`: A–Z, 0–9 and "/", made from the artist's menu lettering,
  see "Stand-in art"); a name with a character the alphabet lacks (";", "?") shows in the plain
  font instead (`DrawnText`'s fallback Text).
- The HUD's pause button lights up on hover but is never selected (`MenuButtonFeedback`'s
  `selectOnHover` off, navigation None), so Space can't press it; `PlayerPunch` ignores a mouse
  click that lands on a HUD button, and leaving the pause menu clears the selection.
- Lives (`LivesScreen`, `Lives Screen`): a full screen (the title's grey, the hero, "×" and the number) shows when a run starts (Start,
  Restart, Play Again, Start over a run) and after each death, with the game frozen. After a
  death the old number shows, a red stroke crosses it out and the new one pops in; the last life
  is a red 1 that shakes. It goes after 2 s, or on any key or click once the number is up: the
  drawn hero flies down and shrinks onto the playable hero (hidden until it lands, then shown in
  its place), "× N" flies in a little arc into the `Lives Count` under the hearts, and the grey
  fades slowly (`flyTime` 0.75 s; `backgroundFadeTime` 1.4 s). The game goes on once the hero
  has landed, while the grey is still fading. Not
  shown over the title, on Continue, or when the last life is lost (You Lost instead). It knows a
  death from a restart by comparing `GameSession.Lives` with the count it last showed. The
  digits, "×" and the strike are built from strokes on the artist's controls sheet (no drawn
  digits exist yet), as white ink tinted in Unity; the hero is `Hero_Idle`.
- Pause (`PauseMenu`, the pause key or the HUD button): Continue, Restart, Quit (to the title),
  with the controls window (keys can be changed there) beside it, and the stats strip across the
  top (`PauseStats`, `Pause Menu/Stats`, added by `MenuSetup`): the artist's ATK, HP and ITEMS
  labels (`Assets/Art/UI/Menus/Stats/`) with the punch damage (2 with the knuckles), hearts now /
  most, and the items carried (knuckles, skateboard, cheese "xN", or NONE) in the drawn capitals,
  on paper inside the drawn box frame. The two windows are drawn a little smaller and lower and
  the strip sits 24 from the top (`MenuSetup.FitPauseLayout`), so the strip clears the controls
  window on wide screens up to 21:9 (a wider screen makes the HUD shorter). The music holds while paused
  and carries on from the same spot on Continue (`Music.SetPaused`). You Won (`WinScreen`): time, deaths and hearts left written next to
  the drawn labels, Play Again, Quit (to the title). You Lost (`LoseScreen`, after the last life):
  Restart, Quit (to the title).
- `GamePause.Freeze()` / `Unfreeze()`: time scale 0/1 and the Player action map off/on, behind
  every menu. Restart and Play Again call `GameSession.StartNewRun()` then
  `ScreenFader.ReloadScene()`.
- Text uses Unity's built-in font until a font is put in `Assets/Art/Fonts/`;
  `HudSetup` picks the first one there for UI it creates. Existing Text components keep their
  font, so after adding one, set it on the HUD's Text components (or select them all and change
  it at once).

## Analytics

- `RunLog` (static, no scene object; a hidden "Run Log" object follows the hero across reloads)
  writes one JSON file per run to `Analytics/` in the game's save folder
  (`Application.persistentDataPath`; on Windows `%USERPROFILE%\AppData\LocalLow\Rob\NoRegRats\Analytics`;
  play in the Unity editor writes to `Analytics (Editor)` instead, so tests never mix with players'
  runs). A run starts with `GameSession.StartNewRun` (Start, Restart, Play Again) and ends with
  You Won (`won`), You Lost (`lost`), starting over or closing the game (`quit`); runs with under 2 s
  of play are not saved. It holds: the outcome, run time, deaths (time, position, part of the level,
  and the cause: the last thing that hurt the hero, set by `RunLog.Hit` in every damage source:
  rat bites and attacks by name, the gun rat's bullet, the Rat King's bin / stomp / vomit, the toxic
  water), checkpoints and items reached and when, cheese eaten, seconds spent in each part (Street
  above y -1, Station above -9.5, Sewers, Arena past x 168; title and menus don't count) and the Rat
  King fight (reached, fights started, phase 2, times tired, finishing blows missed, beaten). Saved
  after each death and checkpoint and at the end, so a crash loses little. Nothing is sent anywhere.
- The game has no link to that folder any more: the title's "Playtest data" link was taken out
  after the showcase (`MenuSetup` removes it if it's there). Open the folder by hand.
- `Analytics/MakeReport.ps1`: collect the folders from every machine into one folder, then
  `powershell -ExecutionPolicy Bypass -File Analytics\MakeReport.ps1 -Folder <that folder>` (no
  `-Folder`: this machine's game folder). It writes `NoRegRats_Analytics_Report.html` there:
  outcome and run-time cards, how far players got, deaths by part and by cause, time per part,
  items taken, the Rat King numbers, and a table of every run. `Analytics/Survey.md` has the six
  showcase survey questions to go with it in the analytics document.

## Effects and audio

- `PuffSpawner` (scene object "Effects"): `PuffSpawner.Spawn(position, size, velocity, color)`
  and `Burst(position, count, size, speed, color)` from anywhere; a fixed pool reuses the oldest
  puff, so nothing is allocated during play. Used for the hero's dust (`HeroEffects`: take-off,
  landing, turning, every stride), shot impacts, rat and Rat King poofs, trash hits, the Heart.
- `CameraFollow2D.ShakeActive(strength, duration)`: hard landings (falling 15+ u/s), the hero
  getting hurt, punches that land, the Rat King's defeat. A weaker shake never cuts a stronger one
  short. Every shake is multiplied by the camera's `shakeScale` (0.35), so all of them can be
  turned up or down in one place.
- `Sfx.Play(Sfx.Sound.X)` (scene object "Audio/Sound Effects"): Jump, Land, Step, Punch (a punch
  that hits nothing), Hit (a punch that lands), RatPoof, Hurt, KingThrow, KingDefeated, Heart,
  Gate, Click (menu buttons), Gunshot (for the shooting rat, `RatShooter`), Push (the scrape every 0.45 s while a box or bin is pushed, from `PushableBox`), Checkpoint (a checkpoint reached; for now the Heart's chime), Blocked (a punch on the shielded Rat King; Land pitched down), Roar (the Rat King between phases and getting up; KingDefeated pitched down). Each entry has its own `pitch` (0 = 1) on top of the random one. Rat attacks use Punch for their swing. Sounds are saved by number in the scenes, so new ones go at the end
  of the list (Punch was Shoot). Each sound has
  a clip list (a random one plays, slightly random pitch) and a volume in the Inspector; empty
  lists are silent. `Music` ("Audio/Music", one AudioSource, so only one track plays at a time)
  plays the level track and switches to the boss track when the fight starts (`Music.PlayBoss`,
  short fade). The final punch on the Rat King cuts the music (`Music.Stop`, from `BossArena` on
  the King's `Health.Died`, with his explosion), and the escape is silent until the level
  reloads. While the title screen is up it plays the menu track (`Music.PlayMenu`, called by
  `TitleMenu`; `Music.ResumeGame` goes back to the level or boss track, or stays silent after
  the King). You Lost also cuts the music (`Music.Stop` from `LoseScreen`); Restart reloads the
  level with its music, Quit plays the title's. `Music.SetPaused` (the pause menu) pauses all audio through `AudioListener.pause`;
  the Sfx source ignores that, so menu clicks still sound. The boss track is `Music/Battle/BattleLoop1.ogg` (Battle Loop #1 from Andrew Sitkov Music's free "Music Loops Mini Set" on the Asset Store; only its five battle loops are in the project, the other four unused; the earlier Paranoid cover was removed, as only copyright-free music is allowed, and the old free `Music/Boss.ogg` is no longer used). The clips are in `Assets/Audio/SFX/` and `Assets/Audio/Music/` (credits in `Assets/Audio/CREDITS.md`) and are assigned in Level1 and MovementTest. Click plays one of two clips, King defeated is two explosions joined into one file.
