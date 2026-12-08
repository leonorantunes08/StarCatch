# StarCatch (Unity)
2D arcade catcher: an astronaut moves left/right at the bottom to catch falling stars and avoid meteors. 3 lives, score + best score, game over, restart. Unity 6 (6000.6), C# 9.

## Commands (through the Coplay MCP tools)
- Compile check: read_console. 0 errors, 0 warnings.
- Test: manage_tools activate group testing, then run_tests (EditMode), then get_test_job until it finishes.
- Never run Unity or dotnet from the command line; the Editor is open — use MCP tools. Play: a human presses Play.

## Map
- Assets/Scenes/Main.unity        the level
- Assets/Scripts/Tuning.cs        all game numbers (Unity units and seconds, Y points up)
- Assets/Scripts/LanternHollow.asmdef  assembly LanternHollow
- Assets/Tests/EditMode/LanternHollow.Tests.EditMode.asmdef  test assembly
- Assets/Tests/EditMode/SmokeTests.cs  EditMode smoke tests

## Rules & Not now
- All game numbers live in Assets/Scripts/Tuning.cs; never rename the LanternHollow namespace or assembly.
- Never edit a test to make it pass. Keep changes small; touch only named files.
- C# 9 block namespaces only (namespace X { }), never namespace X;. Copy Tuning.cs style.
- After every change: read_console, then run the EditMode tests. Same Console error twice = stop and report.
- Never delete assets or scenes; keep every .meta file next to its asset. A human runs git commit.
- Not now: no main menu, no sound, no extra levels, no save system.
