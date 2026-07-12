# AlgoRun — Technical Report

**An educational 2D platformer for teaching sorting algorithms**
Engine: Unity 6 LTS (6000.0) · Language: C# · Rendering: Built‑in 2D

---

## Table of Contents

1. [Introduction](#1-introduction)
2. [Problem Statement](#2-problem-statement)
3. [Objectives](#3-objectives)
4. [Scope](#4-scope)
5. [Technologies Used](#5-technologies-used)
6. [Unity Version](#6-unity-version)
7. [Architecture](#7-architecture)
8. [Folder Structure](#8-folder-structure)
9. [Class Diagram](#9-class-diagram)
10. [Sequence Diagram](#10-sequence-diagram)
11. [Flow Charts](#11-flow-charts)
12. [Sorting Algorithm Explanation](#12-sorting-algorithm-explanation)
13. [Bubble Sort Implementation](#13-bubble-sort-implementation)
14. [Selection Sort Implementation](#14-selection-sort-implementation)
15. [Insertion Sort Implementation](#15-insertion-sort-implementation)
16. [HUD Explanation](#16-hud-explanation)
17. [Save System](#17-save-system)
18. [Physics](#18-physics)
19. [Collision System](#19-collision-system)
20. [UI Design](#20-ui-design)
21. [Challenges](#21-challenges)
22. [Testing](#22-testing)
23. [Future Improvements](#23-future-improvements)
24. [References](#24-references)

---

## 1. Introduction

AlgoRun is a 2‑dimensional puzzle‑platformer whose purpose is pedagogical: it teaches three
foundational comparison‑based sorting algorithms — **Bubble Sort**, **Selection Sort** and
**Insertion Sort** — by turning them into a hands‑on game. Instead of reading pseudocode, the
player physically pushes numbered blocks into ascending order while an always‑visible heads‑up
display (HUD) narrates precisely what the corresponding algorithm would be doing at each moment:
which elements it is *comparing*, which it wants to *swap*, and which *pass* it is on.

The project was built to the standard of a university final‑year project: it follows SOLID
principles and clean architecture, separates engine‑independent logic from Unity‑specific code,
generates all of its own placeholder art and audio in‑engine, and constructs its scenes and
prefabs deterministically through a one‑click editor tool so that it runs correctly on the first
launch with no missing references.

This report documents the design and implementation in full: the architecture, the class and
sequence models, the sorting logic, the HUD, the save system, the physics and collision model, the
UI, the challenges encountered, the testing performed, and possible future work.

---

## 2. Problem Statement

Sorting algorithms are a cornerstone of computer‑science education, yet they are notoriously
difficult for beginners to internalise from static text. Traditional teaching relies on
pseudocode and hand‑traced tables, which:

- are **abstract** — the learner must simulate array mutation mentally;
- are **passive** — there is no feedback loop and no consequence to a wrong step;
- **hide the invariants** — e.g. "after pass *k* of bubble sort the last *k* elements are final";
- **conflate the three algorithms** — students often cannot articulate how selection differs from
  insertion because both "build a sorted region".

**Problem:** *How can we make the mechanics and invariants of Bubble, Selection and Insertion sort
tangible, interactive and memorable for a complete beginner?*

AlgoRun answers this by embodying an array as a row of physical blocks, embodying a "swap" as a
concrete player action, and continuously visualising the algorithm's decision process against the
player's current arrangement.

---

## 3. Objectives

**Primary (educational) objectives**

1. Teach the *comparison and swap* mechanic of Bubble Sort with adjacent highlighting.
2. Teach the *minimum‑search and placement* mechanic of Selection Sort.
3. Teach the *key selection and insertion* mechanic of Insertion Sort.
4. Provide real‑time, per‑step narration (compare / swap / pass) tied to the live arrangement.
5. Reward efficient play with a star rating that references the theoretical optimum.

**Secondary (engineering) objectives**

6. Apply SOLID, OOP and clean architecture with reusable, well‑commented code.
7. Keep sorting logic engine‑independent and unit‑testable.
8. Use ScriptableObjects for data‑driven level configuration.
9. Guarantee a working first run — no missing assets, prefabs, scripts or references.
10. Generate all placeholder assets and scenes programmatically.
11. Provide complete documentation for a Unity beginner.

---

## 4. Scope

**In scope**

- Three playable levels, one per algorithm, with distinct starting arrays.
- Core platformer movement (walk, jump) and a deterministic block‑swap interaction.
- A real‑time HUD (order, moves, algorithm, pass, comparing, swapping, per‑step hint, instructions).
- Star rating (1–3) based on move efficiency versus optimal.
- Full menu system (Main Menu, Level Select, Instructions, Credits, Pause, Settings, Level
  Complete) and a JSON save system for progress and settings.
- Visual/audio feedback: block glow/highlight, door animation, particles, camera follow and shake,
  procedural music and SFX.
- One‑click content generation and a logic self‑test.

**Out of scope**

- Networked / multiplayer play.
- Advanced sorting algorithms (merge, quick, heap) — noted as future work.
- Hand‑authored high‑fidelity art and licensed audio (placeholders are generated instead).
- Mobile/touch input (keyboard is the target).

---

## 5. Technologies Used

| Area | Technology | Notes |
|------|-----------|-------|
| Engine | **Unity 6 LTS (6000.0.78f1)** | Built‑in Render Pipeline, 2D |
| Language | **C# 9 / .NET (Unity runtime)** | Managed scripting |
| UI | **Unity UI (uGUI)** | Legacy `UnityEngine.UI` with the built‑in `LegacyRuntime` font for zero‑setup rendering |
| Physics | **Box2D via Unity `Physics2D`** | `Rigidbody2D`, `Collider2D` |
| Data | **ScriptableObjects** + **JsonUtility** | Level configs and save file |
| Effects | **ParticleSystem**, custom camera | Follow + shake without Cinemachine |
| Input | **Input Manager (legacy)** | Chosen for zero package/config friction |
| Tooling | **Unity Editor scripting** (`AssetDatabase`, `PrefabUtility`, `EditorSceneManager`, `SerializedObject`) | The one‑click bootstrap |
| IDE | **Visual Studio / VS Code / Rider** | Any C# IDE |
| VCS | **Git** | `.gitignore` tuned for Unity |

> **Design decision — input & UI:** the proposal lists the Input System, TextMeshPro and
> Cinemachine as *optional*. To guarantee a correct first run for a beginner (no package import
> pop‑ups, no "Import TMP Essentials" step, no input‑backend switch), AlgoRun deliberately uses the
> **legacy Input Manager**, **uGUI with the built‑in font**, and a **tiny custom camera** instead.
> Each has a clear, documented upgrade path.

---

## 6. Unity Version

The project targets **Unity 6 LTS, version 6000.0.78f1** (changeset `ec8a99a872be`), recorded in
`ProjectSettings/ProjectVersion.txt`. Any Unity 6.0 LTS patch will open and upgrade the project
automatically. The code uses the Unity 6 API surface (e.g. `Rigidbody2D.linearVelocity`,
`Object.FindFirstObjectByType`), so Unity 6.0+ is required.

Package dependencies (`Packages/manifest.json`) are limited to built‑in modules plus `com.unity.ugui`
and `com.unity.2d.sprite`, keeping restore fast and reliable.

---

## 7. Architecture

AlgoRun uses a **layered, component‑based architecture** with a strict dependency direction:
UI and gameplay depend on core services and pure logic, never the reverse.

```
┌───────────────────────────────────────────────────────────────┐
│                         Presentation                           │
│  UI (HUDController, MainMenu, PauseMenu, SettingsMenu,         │
│      LevelCompleteScreen, StarDisplay)                         │
└───────────────▲───────────────────────────────▲───────────────┘
                │                               │
┌───────────────┴───────────────┐   ┌───────────┴───────────────┐
│           Gameplay             │   │          Effects          │
│  LevelController (orchestrator)│   │  CameraController          │
│  PlayerController, Block,      │   │  (follow + shake)         │
│  SortManager, ExitDoor,        │   └───────────────────────────┘
│  StarRating                    │
└───────────────▲────────────────┘
                │ uses
┌───────────────┴───────────────────────────────────────────────┐
│                       Core services (singletons)               │
│  GameManager · AudioManager · SettingsManager · SaveManager    │
│  GameData · SceneNames · Singleton<T> · Enums                  │
└───────────────▲───────────────────────────────▲───────────────┘
                │                               │
┌───────────────┴───────────────┐   ┌───────────┴───────────────┐
│      Data (ScriptableObject)   │   │   Pure logic (no Unity)   │
│  LevelConfig                   │   │  Algorithms: ISorting…,   │
│                                │   │  Bubble/Selection/Insert, │
│                                │   │  SortStep, SortingUtility │
└────────────────────────────────┘   └───────────────────────────┘
```

**Key architectural choices**

- **Separation of pure logic** — the `Algorithms` namespace has *no* `UnityEngine` dependency, so
  it is deterministic and directly testable (see §22). It emits an ordered trace of `SortStep`s.
- **Strategy pattern** — `ISortingAlgorithm` lets each level plug in a different algorithm; the
  rest of the game is agnostic (Open/Closed Principle).
- **Simple Factory** — `SortingUtility.Create(AlgorithmType)` maps data to a concrete strategy.
- **Singletons for cross‑scene services** via a reusable generic `Singleton<T>` base (DRY),
  marked `DontDestroyOnLoad`.
- **Data‑driven levels** — `LevelConfig` ScriptableObjects hold each level's numbers and algorithm.
- **Orchestrator pattern** — `LevelController` wires the scene together but delegates each
  responsibility (swapping, scoring, HUD, camera) to focused components (Single Responsibility).
- **Deterministic construction** — `GameBootstrap` builds every prefab and scene through the Unity
  API and wires private `[SerializeField]` references with `SerializedObject`, so runtime never has
  a missing reference.

---

## 8. Folder Structure

See the tree in `README.md`. Salient points:

- `Assets/Scripts` is subdivided by responsibility (`Core`, `Algorithms`, `Data`, `Managers`,
  `Gameplay`, `UI`, `Effects`).
- `Assets/Editor/Build` holds editor‑only tooling (excluded from builds automatically because it is
  under an `Editor` folder): `SpriteFactory`, `AudioFactory`, `GameBootstrap`, `SelfTest`,
  `EditorBuildHelpers`.
- Generated content (`Sprites`, `Audio`, `Prefabs`, `Scenes`, `Resources/Levels`, `Materials`) is
  produced by the bootstrap and is safe to delete and regenerate.

---

## 9. Class Diagram

```mermaid
classDiagram
    class Singleton~T~ {
      +static T Instance
      +static bool Exists
      #OnAwake()
    }
    class GameManager {
      +GameData Data
      +int CurrentLevel
      +LoadLevel(int)
      +RestartCurrentLevel()
      +LoadNextLevel()
      +RecordLevelResult(level, moves, stars)
      +ApplySavedSettings()
    }
    class AudioManager {
      +PlayMusic(name)
      +PlaySfx(name)
      +SetMusicVolume(v)
      +SetSoundVolume(v)
    }
    class SettingsManager {
      +SetMusicVolume(v)
      +SetSoundVolume(v)
      +SetFullscreen(b)
      +SetResolution(w,h)
      +PersistSettings()
    }
    class SaveManager {
      +Load() GameData
      +Save(GameData)
      +Delete()
    }
    class GameData {
      +LevelProgress[] Levels
      +float MusicVolume
      +float SoundVolume
      +bool Fullscreen
      +CreateDefault() GameData
    }
    Singleton <|-- GameManager
    Singleton <|-- AudioManager
    Singleton <|-- SettingsManager
    GameManager --> GameData
    SettingsManager ..> GameManager
    GameManager ..> SaveManager

    class ISortingAlgorithm {
      <<interface>>
      +string DisplayName
      +string Instructions
      +GenerateSteps(int[]) SortStep[]
    }
    class BubbleSort
    class SelectionSort
    class InsertionSort
    ISortingAlgorithm <|.. BubbleSort
    ISortingAlgorithm <|.. SelectionSort
    ISortingAlgorithm <|.. InsertionSort
    class SortStep {
      +SortStepType Type
      +int IndexA
      +int IndexB
      +int Pass
      +string Description
    }
    class SortingUtility {
      +Create(AlgorithmType) ISortingAlgorithm
      +IsSorted(list) bool
      +CountInversions(list) int
    }
    SortingUtility ..> ISortingAlgorithm
    ISortingAlgorithm ..> SortStep

    class LevelController {
      -LevelConfig config
      -build blocks, track moves
      +HandleSwap()
      +HandleSolved()
    }
    class SortManager {
      +TryPush(Block, dir) bool
      +GetTeachingInfo() TeachingInfo
      +RefreshHighlights()
      +event OnSwapPerformed
      +event OnSolved
    }
    class Block {
      +int Value
      +int SlotIndex
      +MoveToSlot(...)
      +SetHighlight(...)
    }
    class PlayerController {
      +walk / jump / push(E)
      +SetControlsEnabled(b)
    }
    class ExitDoor {
      +Open()
      +event OnPlayerEntered
    }
    class StarRating {
      +Evaluate(moves, optimal) int
    }
    class CameraController {
      +SetTarget(t)
      +Shake(...)
    }
    class HUDController
    class LevelConfig

    LevelController --> SortManager
    LevelController --> PlayerController
    LevelController --> ExitDoor
    LevelController --> HUDController
    LevelController --> CameraController
    LevelController --> LevelConfig
    LevelController ..> StarRating
    LevelController ..> GameManager
    SortManager --> Block
    SortManager ..> ISortingAlgorithm
    PlayerController ..> SortManager
```

---

## 10. Sequence Diagram

**Scenario: the player performs a swap that completes the level.**

```mermaid
sequenceDiagram
    actor Player
    participant PC as PlayerController
    participant SM as SortManager
    participant B as Block(s)
    participant LC as LevelController
    participant HUD as HUDController
    participant Door as ExitDoor
    participant GM as GameManager

    Player->>PC: press E (facing dir)
    PC->>PC: raycast (blockLayer) → hit Block
    PC->>SM: TryPush(block, dir)
    SM->>B: swap slots + MoveToSlot() (hop animation)
    SM-->>LC: OnSwapPerformed
    LC->>HUD: UpdateMoves / UpdateOrder / UpdateTeaching
    SM->>SM: IsSorted(current)?
    alt now sorted
        SM-->>LC: OnSolved
        LC->>HUD: ShowSolvedMessage()
        LC->>Door: Open()  (sfx + particles + animation)
        LC->>GM: RecordLevelResult(level, moves, stars)
        GM->>GM: unlock next level, SaveManager.Save()
        Player->>Door: walk into door
        Door-->>LC: OnPlayerEntered
        LC->>LC: show LevelCompleteScreen(stars, moves)
    else not yet
        SM->>SM: RefreshHighlights()
    end
```

---

## 11. Flow Charts

**Overall game flow**

```mermaid
flowchart TD
    A[Launch] --> B[Main Menu]
    B -->|Play| C[Level Select]
    C -->|choose unlocked level| D[Load Level Scene]
    D --> E[LevelController builds blocks + HUD]
    E --> F{Player sorts blocks?}
    F -->|push E, swap| F
    F -->|ascending order reached| G[Success: door opens]
    G --> H[Player enters door]
    H --> I[Level Complete: stars + moves]
    I -->|Next| D
    I -->|Replay| D
    I -->|Menu| B
    B -->|Quit| J[Exit]
```

**Per‑push decision (SortManager.TryPush)**

```mermaid
flowchart TD
    P[TryPush block, dir] --> Q{solved or animating?}
    Q -->|yes| R[ignore]
    Q -->|no| S{neighbour exists in dir?}
    S -->|no| R
    S -->|yes| T[swap block ↔ neighbour in slot list]
    T --> U[animate to new slots]
    U --> V[raise OnSwapPerformed]
    V --> W{IsSorted?}
    W -->|yes| X[set Solved, raise OnSolved]
    W -->|no| Y[RefreshHighlights]
```

---

## 12. Sorting Algorithm Explanation

All three algorithms are **comparison‑based** and sort the array into **ascending** order. In
AlgoRun the array is the row of block *values*; the player mutates it by swapping neighbours, and
each algorithm's job in the game is to **explain**, at every moment, what it would do next given the
current arrangement.

A crucial modelling decision underpins the scoring. Because the only legal move is swapping two
**adjacent** blocks, the *minimum* number of moves to sort any arrangement equals its number of
**inversions** (pairs out of order). This is algorithm‑independent and is the optimum against which
stars are awarded (`SortingUtility.CountInversions`). It also happens to equal the number of swaps
Bubble Sort performs, reinforcing the Level 1 lesson.

Each algorithm implements `ISortingAlgorithm.GenerateSteps(int[])`, returning an ordered list of
`SortStep`s without mutating the input. The game reads the *first* actionable step(s) of the trace
produced from the **current** arrangement to highlight the compared pair (yellow), the pair to swap
(red), the current minimum/key, and the pass number — this is what makes the HUD update "live" as
the player plays.

| Algorithm | Best | Average | Worst | Extra space | Stable |
|-----------|------|---------|-------|-------------|--------|
| Bubble | O(n) | O(n²) | O(n²) | O(1) | Yes |
| Selection | O(n²) | O(n²) | O(n²) | O(1) | No |
| Insertion | O(n) | O(n²) | O(n²) | O(1) | Yes |

---

## 13. Bubble Sort Implementation

**Idea.** Repeatedly walk the list; compare each adjacent pair and swap if the left is larger. After
pass *k*, the *k* largest values have "bubbled" to the end and are final. An early exit triggers if a
pass makes no swaps.

**Pseudocode**

```
for pass in 0 .. n-2:
    swapped = false
    for i in 0 .. n-2-pass:
        COMPARE a[i], a[i+1]
        if a[i] > a[i+1]:
            SWAP a[i], a[i+1]; swapped = true
    MARK a[n-1-pass] sorted
    if not swapped: break
```

**In AlgoRun** (`Assets/Scripts/Algorithms/BubbleSort.cs`) each `COMPARE`, `SWAP` and `MARK` becomes a
`SortStep` carrying the 1‑based pass number and a plain‑English description such as *"5 is bigger than
2 – swap them"*. The Level 1 HUD therefore shows adjacent comparisons, highlights compared blocks in
yellow and swap candidates in red, and displays the pass count.

---

## 14. Selection Sort Implementation

**Idea.** For each position *i* from left to right, scan the unsorted remainder to find the index of
the smallest value, then place it at *i*. The "current minimum" updates as the scan proceeds.

**Pseudocode**

```
for i in 0 .. n-2:
    minIndex = i           # SELECT-MIN i
    for j in i+1 .. n-1:
        COMPARE a[minIndex], a[j]
        if a[j] < a[minIndex]: minIndex = j   # SELECT-MIN j
    if minIndex != i: SWAP a[i], a[minIndex]
    MARK a[i] sorted
```

**In AlgoRun** (`SelectionSort.cs`) the `SelectMinimum` step drives the purple "current smallest"
highlight, the `Compare` steps drive the yellow highlight during the search, and the final `Swap`
step shows the placement — matching the Level 2 teaching goals (highlight minimum, show searching,
show placement).

---

## 15. Insertion Sort Implementation

**Idea.** Grow a sorted region on the left. Take the next element (the *key*), compare it backwards
and shift larger elements right until the key drops into place.

**Pseudocode**

```
for i in 1 .. n-1:
    key = a[i]             # SELECT-KEY i
    j = i-1
    while j >= 0 and a[j] > key:
        COMPARE a[j], key
        SWAP (shift) a[j] → a[j+1]
        j = j-1
    a[j+1] = key           # INSERT at j+1
```

**In AlgoRun** (`InsertionSort.cs`) the `SelectKey` step tints the current element teal, each shift is
emitted as a `Compare`+`Swap` pair (so the player sees the key sliding left), and the `Insert` step
marks the drop position — matching the Level 3 goals (highlight current element, show insertion
position, animate insertion).

---

## 16. HUD Explanation

The HUD (`Assets/Scripts/UI/HUDController.cs`) updates in real time and shows everything the
proposal requires:

- **Current block order** — e.g. `5  2  8  1  4`, with the currently *compared* positions tinted
  yellow and *swap* positions tinted red via rich text.
- **Move counter** — increments on every successful swap.
- **Optimal** — the inversion count, shown so the player can aim for 3 stars.
- **Current algorithm** — the level's algorithm name.
- **Current pass** — from the live step trace.
- **Elements being compared** — the pair the algorithm looks at next.
- **Elements being swapped** — the pair the algorithm would exchange next.
- **Per‑step hint** — the human‑readable description of the next step.
- **Instructions** — the algorithm's one‑paragraph explanation.
- **Solved banner** — appears when the row is sorted ("Walk into the door →").

The HUD is a passive view: `LevelController` pushes updates to it after every change
(`UpdateOrder`, `UpdateMoves`, `UpdateTeaching`), which keeps rendering decoupled from game logic.

---

## 17. Save System

`SaveManager` (static) serialises a `GameData` object to JSON in
`Application.persistentDataPath/algorun_save.json` using `JsonUtility`. It is defensive: a missing or
corrupt file simply yields a fresh default save (level 1 unlocked). `GameData` stores, per the
proposal:

- **Unlocked levels** and, per level, **best stars** and **best (fewest) moves**;
- **settings** — music volume, sound volume, fullscreen, resolution.

`GameManager` owns the loaded `GameData`, applies settings on start‑up, and calls
`RecordLevelResult` after each clear to keep the best score, unlock the next level, and persist.
`SettingsManager` writes changes back through `GameManager` and persists on close. Because
`GameData` contains only plain serialisable fields, it round‑trips cleanly.

---

## 18. Physics

Movement uses Unity's 2D physics (`Physics2D`, Box2D under the hood):

- The **player** is a dynamic `Rigidbody2D` with `gravityScale = 3` and frozen rotation, using a
  `CapsuleCollider2D`. Horizontal motion sets `linearVelocity.x` each `FixedUpdate`; jumping sets
  `linearVelocity.y` to a fixed impulse when grounded.
- **Ground detection** uses `Physics2D.OverlapCircle` at the collider's feet against the *Ground*
  layer, so the player can only jump when standing on ground.
- **Blocks** are **kinematic** `Rigidbody2D`s; their positions are driven by script
  (`Block.MoveToSlot` lerps with a sine‑curve hop for swaps), giving predictable, puzzle‑grade
  motion rather than emergent physics.
- **Determinism:** all input reads happen in `Update`; physical changes happen in `FixedUpdate`,
  and jump requests are queued between them to avoid missed inputs.

---

## 19. Collision System

Custom **layers** are created by the bootstrap: *Ground*, *Block*, *Player*.

- **Push detection** is a `Physics2D.Raycast` from the player centre in the facing direction,
  filtered to the *Block* layer. Blocks use **trigger** colliders so the player moves through the
  row freely and can address any adjacent pair; the raycast still detects triggers (and, because
  queries start inside colliders, targets the block the player is standing on).
- **Grounding** filters to the *Ground* layer only, so the player cannot "ground‑jump" off blocks.
- **The exit door** uses an `isTrigger` `BoxCollider2D`; `OnTriggerEnter2D` fires `OnPlayerEntered`
  only once the door has opened, driving the completion flow.

This layered approach keeps each query cheap and unambiguous, and avoids accidental collisions
between unrelated objects.

---

## 20. UI Design

The UI is built with **uGUI** and Unity's built‑in `LegacyRuntime` font (no font import step). A
`CanvasScaler` set to *Scale With Screen Size* (reference 1920×1080) keeps layouts consistent across
resolutions. Screens implemented:

- **Main Menu** — Play, Instructions, Credits, Settings, Quit; a **Level Select** panel with lock
  icons on locked levels.
- **Pause Menu** — Resume, Restart, Settings, Main Menu (freezes time via `Time.timeScale = 0`).
- **Settings** — music/sound sliders, fullscreen toggle, resolution cycle (prev/next), Close;
  changes apply live and persist.
- **Level Complete** — animated star row (`StarDisplay`), move count vs optimal, Replay / Next /
  Menu.
- **In‑game HUD** — as described in §16.

Every button plays a click SFX, and interactive states use uGUI `ColorBlock` transitions. All of
this is constructed in code by `GameBootstrap`/`UIBuilder`, so references are never lost.

---

## 21. Challenges

1. **Guaranteeing a correct first run without hand‑authoring scene YAML.** Hand‑written `.unity`
   and `.prefab` files are the most common source of broken references. *Solution:* build everything
   through the Unity API in `GameBootstrap` and wire private serialized fields via `SerializedObject`
   — deterministic and reference‑safe.
2. **Designing a swap interaction that can reach any pair.** An early "walk‑into‑block" model made
   only the end blocks reachable and could oscillate two blocks while a key was held. *Solution:*
   trigger‑collider blocks the player passes through, plus an explicit one‑press **E** push in the
   facing direction — deterministic, no oscillation, any pair reachable.
3. **Making the HUD teach against a player‑mutated array.** *Solution:* regenerate the algorithm's
   step trace from the *current* values each change and surface the first actionable step(s).
4. **Zero‑setup art, audio and fonts.** *Solution:* procedural sprite and WAV generators, and the
   built‑in font, so no external assets or import pop‑ups are needed.
5. **Fair, algorithm‑independent scoring.** *Solution:* use inversion count as the optimal move
   count, which is exactly the minimum number of adjacent swaps.

---

## 22. Testing

**Automated logic tests** — `AlgoRun ▸ Run Logic Self-Test` (`SelfTest.cs`) verifies, without any
extra packages:

- each algorithm's swap trace, when replayed, fully sorts a range of inputs (including already‑
  sorted, reversed, and single‑element arrays), and never mutates the input;
- inversion counting (`[3,2,1] → 3`, `[5,2,8,1,4] → 6`, etc.);
- star thresholds (optimal → 3★, ≤1.5× → 2★, above → 1★, trivial → 3★);
- `IsSorted` on ascending / non‑ascending inputs.

**Manual test matrix** (performed in‑editor):

| Feature | Test | Expected |
|---------|------|----------|
| Movement | A/D, arrows | Player walks, sprite flips |
| Jump | Space on ground / mid‑air | Jumps only when grounded |
| Push | E facing a block | Swaps with neighbour; move counter +1 |
| Highlighting | during play | Compared = yellow, swap = red, min/key tinted, in‑place = green |
| Door | on sort | Opens with sfx/particles; walking in shows complete screen |
| Stars | optimal vs wasteful play | 3 / 2 / 1 stars as per thresholds |
| Save | clear L1, relaunch | L2 unlocked; best stars/moves persist |
| Pause | Esc/P | Freezes; Resume/Restart/Menu work |
| Settings | sliders/toggle/res | Apply live and persist |
| Camera | move / mistake | Follows smoothly; shakes on a worsening swap |

**Robustness:** managers self‑deduplicate across scenes; the save loader tolerates missing/corrupt
files; the bootstrap is idempotent.

---

## 23. Future Improvements

- Add **Merge**, **Quick** and **Heap** sort levels (the Strategy interface already supports this).
- **TextMeshPro** upgrade for crisper text; **Cinemachine** for richer camera work; the new
  **Input System** for rebindable controls and gamepad support.
- A **step‑through "watch the algorithm"** mode that auto‑plays the trace for demonstration.
- **Hand‑crafted art/audio** to replace placeholders; animated player sprite sheets.
- **Accessibility**: colour‑blind‑safe highlight palette, adjustable text size, remappable keys.
- **Analytics** of common mistakes to tune difficulty; a level editor exposing `LevelConfig`.
- **Automated play tests** using the Unity Test Framework and PlayMode tests.

---

## 24. References

1. Cormen, Leiserson, Rivest, Stein — *Introduction to Algorithms*, MIT Press.
2. Sedgewick & Wayne — *Algorithms* (4th ed.), Addison‑Wesley.
3. Unity Technologies — *Unity Manual & Scripting API* — <https://docs.unity3d.com/>.
4. Unity Technologies — *2D game development* — <https://learn.unity.com/>.
5. Erich Gamma et al. — *Design Patterns: Elements of Reusable Object‑Oriented Software* (Strategy,
   Factory, Singleton).
6. Robert C. Martin — *Clean Architecture* and the SOLID principles.
7. Box2D physics — <https://box2d.org/>.

---

*End of Technical Report.*
