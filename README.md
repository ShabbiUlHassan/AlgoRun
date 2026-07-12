# AlgoRun — A 2D Platformer for Teaching Sorting Algorithms

AlgoRun is a small, polished 2D puzzle‑platformer built in **Unity 6 LTS (6000.0)** with **C#**.
You play a friendly character who pushes numbered blocks into **ascending order**. Each of the
three levels teaches a classic sorting algorithm and highlights, in real time, exactly what that
algorithm is doing:

| Level | Algorithm | What it teaches |
|------:|-----------|-----------------|
| 1 | **Bubble Sort** | Comparing and swapping *adjacent* blocks, pass by pass |
| 2 | **Selection Sort** | Scanning for the *minimum* and placing it |
| 3 | **Insertion Sort** | Picking up a *key* and inserting it into the sorted part |

When the blocks are sorted the **exit door unlocks**; walk into it to finish the level and earn
**1–3 stars** based on how few moves you used.

---

## ⭐ TL;DR — get it running in 4 steps

> You need to do this once. Everything else (all art, sound, scenes and prefabs) is generated for
> you by a single menu click.

1. **Install the Unity Editor.** Open **Unity Hub** → *Installs* → *Install Editor* →
   choose **6000.0.78f1** (or any Unity 6.0 LTS) → include **Windows Build Support**.
   (Unity Hub is already installed on this machine.)
2. **Open the project.** In Unity Hub → *Projects* → *Add* → select the `AlgoRun` folder →
   click it to open. Sign in with a free Unity account if prompted (Unity Personal is free).
3. **Build the game content.** In the Unity menu bar click **`AlgoRun ▸ Build Entire Game`**,
   confirm the dialog, and wait a few seconds. This creates all sprites, sounds, prefabs and the
   four scenes, fully wired.
4. **Play.** Press the ▶ **Play** button at the top of the editor. Enjoy!

To make a standalone `.exe`: **File ▸ Build Settings ▸ Build** (see *Building an executable* below).

---

## 🎮 Controls

| Action | Keys |
|--------|------|
| Walk left / right | `A` / `D` or `←` / `→` |
| Jump | `Space`, `W`, or `↑` |
| **Push the block you face** (swap with its neighbour) | `E` |
| Restart level | `R` |
| Pause | `Esc` or `P` |

**How pushing works:** walk up to (or stand on) a block, face the direction you want it to move,
and press **`E`**. The block swaps places with its neighbour on that side. Watch the HUD: the
blocks the algorithm is **comparing** glow yellow and the ones it wants to **swap** glow red.

---

## 📥 Installing Unity (full instructions)

1. **Unity Hub** — already installed. If you ever need it again, get it from
   <https://unity.com/download> or run `winget install Unity.UnityHub`.
2. **Sign in / licence** — open Unity Hub, click the account icon (top‑left), sign in or create a
   free account, then *Preferences ▸ Licenses ▸ Add ▸ Get a free personal license*.
3. **Install the Editor** — Unity Hub → *Installs* → *Install Editor* → pick **6000.0.78f1**
   (the version this project targets) → on the *Add modules* screen tick **Windows Build Support
   (Mono)** → *Install*. This is a large download (several GB); let it finish.
   *(A background download of this exact version may already have been started for you.)*

## 📂 Opening the project

1. Unity Hub → *Projects* → *Add* → browse to and select this `AlgoRun` folder.
2. If Hub warns the editor version differs, choose your installed Unity 6 LTS and let it open —
   Unity will upgrade the project automatically.
3. First open takes a minute while Unity imports and compiles. When the *Console* shows no red
   errors, you're ready.

## 🏗️ Building the game content (one click)

Everything visual and audible is generated in‑engine so there are **no missing assets**:

- Menu bar → **`AlgoRun ▸ Build Entire Game`** → **Build it!**
- This generates placeholder **sprites** (`Assets/Sprites`), **sounds**
  (`Assets/Resources/Audio`), **level configs**, all **prefabs** (`Assets/Prefabs`), and the four
  **scenes** (`Assets/Scenes`), and registers them in *Build Settings*.
- It is safe to re‑run at any time; it overwrites its own output.

You can also run **`AlgoRun ▸ Run Logic Self-Test`** to verify the sorting logic in the Console.

## ▶️ Running in the editor

Open `Assets/Scenes/MainMenu.unity` (double‑click) and press **Play**. From the menu choose
*Play ▸ Level 1*.

## 🖥️ Building an executable (.exe)

1. **File ▸ Build Settings…**
2. Confirm the *Scenes In Build* list shows `MainMenu`, `Level1_BubbleSort`,
   `Level2_SelectionSort`, `Level3_InsertionSort` (the bootstrap adds these automatically).
3. Platform: **Windows, Mac, Linux** → Target Platform **Windows** → **Build**.
4. Choose an output folder (e.g. `Builds/`). Unity produces `AlgoRun.exe` plus a `*_Data` folder —
   keep them together. Double‑click the `.exe` to play.

---

## 🗂️ Folder structure

```
AlgoRun/
├─ Assets/
│  ├─ Animations/        Animator/animation assets (door open is code-driven)
│  ├─ Audio/             (generated) music + SFX .wav placeholders
│  ├─ Editor/Build/      Editor-only tools: sprite & audio generators, the one-click
│  │                     GameBootstrap, and the logic SelfTest
│  ├─ Fonts/             UI uses Unity's built-in LegacyRuntime font (zero-setup)
│  ├─ Materials/         (generated) particle material
│  ├─ Particles/         particle prefabs / notes
│  ├─ Prefabs/           (generated) Player, Block, ExitDoor, Managers …
│  ├─ Resources/         (generated) LevelConfig assets + Audio clips (runtime-loaded)
│  ├─ Scenes/            (generated) MainMenu + 3 level scenes
│  ├─ Scripts/
│  │  ├─ Algorithms/     Sorting strategies + step traces (engine-independent, testable)
│  │  ├─ Core/           Singletons, enums, GameData, SceneNames
│  │  ├─ Data/           LevelConfig ScriptableObject
│  │  ├─ Effects/        CameraController (follow + shake)
│  │  ├─ Gameplay/       PlayerController, Block, SortManager, ExitDoor, LevelController…
│  │  ├─ Managers/       GameManager, AudioManager, SaveManager, SettingsManager
│  │  └─ UI/             HUD, menus, level-complete, star display
│  ├─ Sprites/           (generated) all placeholder art
│  ├─ StreamingAssets/   (unused, reserved)
│  └─ UI/                shared UI notes
├─ Packages/manifest.json
├─ ProjectSettings/
└─ Docs/                 Technical Report, Gameplay Document, Unity Beginner Guide
```

## 🧠 How the code is organised (quick tour)

- **Sorting is separated from Unity.** `Assets/Scripts/Algorithms` contains pure C# that turns an
  array into an ordered list of `SortStep`s (compare / swap / select-min / insert). This is what
  drives the live teaching HUD *and* what the self-test verifies.
- **Managers are singletons** (`GameManager`, `AudioManager`, `SettingsManager`) that persist
  across scenes. `SaveManager` writes JSON to Unity's per-user save folder.
- **A level is orchestrated by `LevelController`**, which builds the blocks from a `LevelConfig`
  ScriptableObject, tracks moves, keeps the HUD in sync, awards stars, and opens the door.
- **The whole scene/prefab graph is generated by `GameBootstrap`** through Unity's API, so every
  reference is wired correctly — there are no broken prefabs or missing scripts.

---

## ❓ Troubleshooting

| Symptom | Fix |
|---------|-----|
| Menu **`AlgoRun`** is missing | Wait for Unity to finish compiling (bottom‑right spinner). Check the *Console* for red errors. |
| “The associated script can not be loaded” / pink or blank screen | Run **`AlgoRun ▸ Build Entire Game`** again after scripts finish compiling. |
| Blocks show no numbers | Re‑run the bootstrap; it regenerates the label font binding. |
| No sound | Check **Settings** volumes aren’t at zero; ensure `Assets/Resources/Audio/*.wav` exist (re‑run bootstrap). |
| Buttons don’t click | There must be one **EventSystem** in the scene — the bootstrap creates it; re‑run if you deleted it. |
| Wrong Unity version prompt | Open with any **Unity 6.0 LTS**; let it upgrade. |
| Scenes not in Build Settings | Re‑run the bootstrap, or add them via *File ▸ Build Settings ▸ Add Open Scenes*. |

More detail lives in **`Docs/UnityBeginnerGuide.md`** (written for someone who has never used Unity)
and **`Docs/TechnicalReport.md`**.

---

## 📜 Credits & licence

Created as an educational final‑year‑style project. Code, placeholder art and audio are generated
in‑engine and free to reuse for learning. Built with Unity and C#.
