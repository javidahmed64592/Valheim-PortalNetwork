# Portal Network

Teleport to any portal through a map interface without tag linking. Search, group and rename portals, travel home or back with a key, and keep portals public or private.

A Valheim mod made with BepInEx, Harmony and Jotunn.

## Before you change something

- The standards and pitfalls for all the mods are in the [ModKit guide](https://github.com/javidahmed64592/Valheim-ModKit/tree/main/docs/source/guide), usually also next to this repository in `../Valheim-ModKit/docs/source/guide/`. Read `standards.rst` before adding code, and `pitfalls.rst` before touching multiplayer, saving, keys or screens.
- [docs/design.md](docs/design.md) says how this mod works and why. Keep it true when you change the mod.
- Look facts about the game up in its files (`modkit`, `../valheim-decompiled`) instead of guessing.

## Commands

```sh
dotnet build -c Release                              # Needs VALHEIM_DIR and BEPINEX_PROFILE_DIR
dotnet format --verify-no-changes                    # A build doesn't report every style error that CI does
dotnet test tests/Tests.csproj                       # Unit tests; they run without the game
devharness --profile Dev check game-checks/travel.py # Checks in the real game
```

The `ci-local` skill runs what CI runs.

## Rules

- Files that all mods share, such as `Core/SafePatcher.cs`, are changed in ModKit's `mod-template/` first. CI warns when a copy here differs.
- A patch class without `[Feature]` is core: if it fails, the whole mod turns off.
- Player-facing text is a token in `Core/PortalNetworkLocalization.cs`.
- Every change that players notice gets a line under `## Unreleased` in `CHANGELOG.md`.
- Never commit anything from the game: no assets, no decompiled code.
- The server decides everything. Never trust what a client says about who it is or what it may do.
- When what is sent over the network changes, raise the number in `Network/PortalNetworkRpc.cs` and the mod's minor version.
