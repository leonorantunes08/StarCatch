# StarCatch (Unity)
2D arcade vertical slice built from the StarCatch game briefing (started from the Lantern Hollow starter project). Unity 6000.6.12f1, C# 9. Move horizontally to catch falling stars (+10) and dodge meteors (3 lives, R to restart).
## Project Files
- `Assets/Scenes/Main.unity` — main gameplay scene; `Assets/Scripts/Tuning.cs` — all gameplay and tuning constants
- `Assets/Scripts/` — `Player.cs`, `PlayerController.cs`, `StarSpawner.cs`, `MeteorSpawner.cs`, `GameState.cs`, `StarGameController.cs`
- `Assets/Tests/EditMode/` — `SmokeTests.cs`, `PlayerTests.cs`, `StarTests.cs`, `MeteorTests.cs`, `GameStateTests.cs`
- `Assets/Art/` and `Assets/Resources/Art/` — 5 AI-generated sprites (originals kept in `Assets_generated/`)
## Commands (Coplay MCP tools)
- Compile: `read_console` (0 errors, 0 warnings). Test: `manage_tools` (activate testing), `run_tests` (EditMode), then `get_test_job`.
- Never run Unity or `dotnet` from the command line. A human presses Play.
## Rules
- Do not rename the `LanternHollow` namespace or assembly. Unity uses C# 9: block namespaces only (`namespace LanternHollow { }`).
- All game numbers live in `Assets/Scripts/Tuning.cs`. Keep changes small; touch only files named in the task and ask before adding packages.
- Run `read_console` and the EditMode tests after every change. Same Console error twice = stop and report. Never edit an existing test to make it pass.
- Never delete assets, `Assets_generated/`, or scenes; keep `.meta` files. A human runs `git commit` — do not run `git commit`.
## Out of Scope
No menus, no sound, no animations, no Level 2 (homing meteors), no Level 3 (ground hazards).