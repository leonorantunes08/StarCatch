# StarCatch — Vertical Slice

A fast-paced 2D arcade vertical slice where you move horizontally along the bottom of the screen to catch falling stars for points (+10) while dodging meteors (3 lives). When all 3 lives are lost, the game shows your Final Score and Best Score and lets you press `R` to restart.

## Starting Point
- **Chosen starting point:** Started from the class starter project **Lantern Hollow**, adapted to build the **StarCatch** vertical slice from my game briefing.
- **Game briefing link:** https://drive.google.com/file/d/1e2CPHc1m6ik3MV1t906IXKUUDLF1_xG6/view

## Controls
- **Move Left / Right:** `Left` / `Right` Arrow keys or `A` / `D`
- **Restart (on Game Over):** `R`

## How to Run

### Option 1: Packaged Build (macOS)
1. Download and unzip the macOS build archive inside the `Build/` folder.
2. Run `StarCatch.app` on macOS.

### Option 2: Clean Clone (Unity Editor)
1. Clone this repository and open the root folder in **Unity Hub** using **Unity 6000.6.12f1**.
2. Open `Assets/Scenes/Main.unity`.
3. Press **Play** in the Unity Editor.
4. *(Optional)* To run automated tests: open **Window > General > Test Runner**, select the **EditMode** tab, and click **Run All** (all 9 tests should pass).

## Coding-Agent Gameplay System & Agent Type
- **System:** The star catch and meteor hit detection rule (`CatchRadius` / `HitRadius` checks).
- **Agent type:** **Simple reflex agent** — the catch/hit rule acts purely on the current-frame distance between the player and each falling object against `Tuning.cs` thresholds, with no memory of past states or future goals.

## Placeholders and Missing Features
Per the StarCatch briefing and vertical-slice scope, the following are intentionally missing or simplified:
- **Level 2 (homing meteors) and Level 3 (persistent ground meteor hazards):** Not implemented; this vertical slice focuses on the complete Level 1 start-to-Game-Over-to-restart loop.
- **Main Menu & Pause Menu:** Not implemented; the game starts directly in `Main.unity`.
- **Animations & Particle Effects:** Not implemented; sprites are static 2D sprites.
- **Sound & Music:** Not implemented (optional for this assignment).