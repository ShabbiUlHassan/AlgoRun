# AlgoRun — Gameplay Document

## Game Story

Deep inside the **Machine of Order**, data has fallen into chaos. You are **Sorty**, a small
maintenance bot whose job is to restore order to three malfunctioning conveyor rooms. Each room
holds a row of glowing numbered blocks jumbled out of sequence, and each room's control panel obeys
a different sorting rule. Push the blocks into ascending order and the exit door will power on — do
it in as few moves as possible to earn a perfect three‑star rating and keep the Machine running.

Three rooms, three lessons: **Bubble**, **Selection** and **Insertion** sort.

## Controls

| Action | Keys |
|--------|------|
| Walk left / right | `A` / `D` or `←` / `→` |
| Jump | `Space`, `W`, or `↑` |
| Push the faced block (swap with neighbour) | `E` |
| Restart level | `R` |
| Pause / resume | `Esc` or `P` |
| Menus | Mouse click |

## Gameplay Flow

1. From the **Main Menu**, choose **Play** and pick an unlocked level.
2. The room loads with the blocks in a scrambled order and the HUD explaining the current algorithm.
3. Walk to a block, face the direction you want it to move, and press **E** to swap it with its
   neighbour. The move counter ticks up.
4. Use the coloured highlights as a guide: **yellow** = the algorithm is comparing these; **red** =
   it wants to swap these; **green** = already in the right final place.
5. When every block is in ascending order, a success chime plays, particles burst, and the **door
   opens**.
6. Walk into the door to finish. The **Level Complete** screen shows your stars and move count.
7. Continue to the next level, replay for a better score, or return to the menu. Progress is saved.

## Player Journey

- **Level 1 (Bubble):** the player learns the basic verbs — *compare* and *swap adjacent* — and
  discovers that big numbers drift to the right pass by pass.
- **Level 2 (Selection):** the player learns to *search for the smallest* and place it, seeing the
  "current minimum" highlight travel along the row.
- **Level 3 (Insertion):** the player learns to *pick up a key* and *insert* it into the sorted part,
  watching the key slide left past larger blocks. Six blocks make it the biggest challenge.
- Across all three, the player is nudged from "just solve it" toward "solve it *optimally*" by the
  star system.

## Level Explanation

| Level | Scene | Algorithm | Starting order | Optimal moves (inversions) |
|------:|-------|-----------|----------------|----------------------------|
| 1 | `Level1_BubbleSort` | Bubble Sort | `5 2 8 1 4` | 6 |
| 2 | `Level2_SelectionSort` | Selection Sort | `8 3 6 1 9` | 5 |
| 3 | `Level3_InsertionSort` | Insertion Sort | `5 2 9 1 7 3` | 8 |

(You can change any of these in the level `LevelConfig` assets — see the Beginner Guide.)

## Winning Conditions

- Arrange all blocks into **ascending order** (smallest on the left), then **enter the open door**.
- Clearing a level **unlocks the next** and records your **best stars** and **fewest moves**.

## Losing Conditions

AlgoRun is a **no‑fail, low‑stress puzzle game** — there is no death, timer or game‑over. The only
"cost" of mistakes is efficiency: unnecessary swaps lower your star rating, and a swap that makes the
row *less* sorted triggers a small **camera shake** as gentle feedback. You can press **R** to
restart a room at any time.

## Scoring

- Every successful swap counts as **one move** (shown live on the HUD).
- The **optimal** number of moves equals the number of *inversions* in the starting arrangement —
  the minimum possible number of adjacent swaps.

## Star Rating

| Stars | Condition |
|:-----:|-----------|
| ★★★ | Solved in the **optimal** number of moves |
| ★★☆ | Solved within **1.5×** the optimal |
| ★☆☆ | Anything more |

Your best rating per level is saved.

## Algorithms Explained (player‑friendly)

- **Bubble Sort** — Compare two neighbours; if the left is bigger, swap. Sweep again and again. Big
  numbers "bubble" to the right.
- **Selection Sort** — Find the smallest block in the rest of the row and bring it to the front.
  Repeat for the next slot.
- **Insertion Sort** — Take the next block and slide it left until it sits just after a smaller
  block. The left side stays sorted as you go.

## Screenshots

> Screenshots are added after the first run. To capture them: enter Play mode, press the editor's
> screenshot shortcut or use *Window ▸ General ▸ Game* → right‑click ▸ *Save*, and drop the images
> here (`Docs/`). Suggested shots: Main Menu, each level mid‑sort with highlights, the Level Complete
> screen with three stars.

Placeholders:
- `screenshot_mainmenu.png`
- `screenshot_level1_bubble.png`
- `screenshot_level2_selection.png`
- `screenshot_level3_insertion.png`
- `screenshot_levelcomplete.png`

## Tips

- Follow the **red** highlight — it shows the swap the algorithm would make next; matching it keeps
  you close to optimal.
- Green blocks are already correct; leave them alone.
- Plan before pushing — every extra swap costs a star.
- Stuck? Press **R** to reset and try a cleaner sequence.

## Known Limitations

- Placeholder (in‑engine generated) art and audio — intentionally simple.
- Keyboard only; no gamepad/touch yet.
- Three levels / three algorithms (extensible by design).
- The teaching overlay explains the algorithm conceptually; the player's physical swaps are always
  adjacent, so Selection/Insertion are illustrated rather than literally re‑enacted step‑for‑step.
