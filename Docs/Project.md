# Project

Documentation for this repository's own tooling and workflow.

## Requirements

Godot 4.7.2 (.NET build) as `godot` on the path, and the .NET 10 SDK.

## Layout

The game is a single project, `TownSim.csproj`, at the root beside its solution file (so `dotnet format` must be given the project): code in `Source/`, tests in `Tests/` (compiled in Debug builds only), the main scene in `Scenes/`, art in `Assets/`.

## Scripts

`Scripts/` holds file-based C# apps, run from the root with `dotnet run --file Scripts/<Name>.cs` (without `--file`, `dotnet run` runs the game project instead).

- `Scripts/Run.cs` - builds, imports the assets and starts the game.
- `Scripts/Reimport.cs` - clears Godot's imported assets and shader caches and imports again.
- `Scripts/Balance.cs` - prints what each obstacle, refit and boss costs or pays, read from the catalog sources, to compare a retune against the intended curve.
- Pictures of places are taken by `ScreenshotTests`: `SHOT_DIR=<folder> xvfb-run -a godot --path . --run-tests=ScreenshotTests --quit-on-finish` writes a PNG of each far place (the sea, every island's landing, camp and boss lair, the mine's deep floors and the harbor and lift) and does nothing without `SHOT_DIR`.
- `Scripts/MakeArt.cs` - regenerates the art in `Assets/` (atlas, title backdrop, icon and pixel fonts); the same code always gives the same bytes. Import the assets again afterwards.
- `Scripts/Publish.cs` - cuts a release (see Publishing below). A manual, human-only action; needs the `gh` command line tool.

## Publishing

Run `Scripts/Publish.cs` locally to cut a release:

1. It prompts for the version to publish (e.g. `1.2.3`).
2. It creates the GitHub Release (and its underlying tag) for that version locally via `gh release create` - done locally because a repo ruleset blocks the default `GITHUB_TOKEN` from creating tags.
3. It dispatches `build.yml`'s `workflow_dispatch` trigger with the version as input. The workflow verifies the dispatcher has Admin permission on the repo, refuses to run from anything but `main`, exports Windows and Linux builds via Godot's own export system, adds `LICENSE` and `THIRD-PARTY-NOTICES.txt`, zips each and uploads them as release assets.
4. It waits for that run to finish, rolling the release/tag back if the workflow fails, so a failed publish never leaves one behind. If it can't confirm the run happened at all, it leaves the release in place instead, rather than risk deleting one that's still running.

The export presets are in `export_presets.cfg`.

## Workflows

- `.github/workflows/build.yml` - on every push/PR to `main`, builds in locked mode and in the `ExportRelease` configuration, verifies formatting (`dotnet format TownSim.csproj --verify-no-changes`, never applies fixes), and runs the whole test suite inside Godot, which local verification does not; its `publish` job (see Publishing above) only runs on `workflow_dispatch`, gated on the dispatcher having Admin permission on the repo and the run being on `main`. Both jobs install .NET 10 into a private `DOTNET_INSTALL_DIR`, so that Godot cannot roll forward to a newer runtime shipped with the runner image.
- `.github/workflows/codeql.yml` - CodeQL security analysis on push/PR to `main` and a weekly schedule.

## Local exports

Exporting from a local checkout (`godot --headless --export-release ...`) restores the smaller `ExportRelease` package set over `packages.lock.json`. Discard that change (`git restore packages.lock.json`) before committing; the publish job is unaffected, since it exports from a fresh checkout. An `ExportDebug` build keeps the test packages and `Tests/`, as `Debug` does, because Godot defines `DEBUG` for it and the `#if DEBUG` code would not compile without them.
