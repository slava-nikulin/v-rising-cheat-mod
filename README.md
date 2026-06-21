# SlavaTweaks

SlavaTweaks is a server-side BepInEx mod for V Rising **v.1.1.13**. Commands are provided through VampireCommandFramework.

## Requirements

- V Rising
- BepInEx for V Rising
- VampireCommandFramework
- ServerLaunchFix for single-player / Host & Play only

ServerLaunchFix is not required for a standalone dedicated server. These dependencies are not bundled with this repository.

## Installation

### Single-player / Host & Play

1. Install BepInEx into the V Rising game directory.
2. Copy the following files into `BepInEx/plugins`:
   - `ServerLaunchFix.dll`
   - `VampireCommandFramework.dll`
   - `SlavaTweaks.dll`
3. Start the game.

The first launch may take longer while BepInEx and the bundled server files are initialized.

### Dedicated Server

1. Install BepInEx into the dedicated server directory.
2. Copy the following files into `BepInEx/plugins`:
   - `VampireCommandFramework.dll`
   - `SlavaTweaks.dll`
3. Start or restart the server.

ServerLaunchFix is not needed on a standalone dedicated server.

## Commands

| Command | Arguments | Admin only | Description |
| ------- | --------- | ---------- | ----------- |
| `.s-blood` | `[mode=toggle]` | No | Toggle forcing consumable NPC and mob blood quality to 100%. Accepts `on`, `off`, or `toggle`. |
| `.s-cd` | `[mode=toggle]` | No | Toggle cooldown recovery at x100. Accepts `on`, `off`, `reset`, or `toggle`. |
| `.s-speed` | `<multiplier>` | No | Set a persistent movement-speed multiplier from greater than `0` through `10`; use `1` to disable it and restore the captured speed. |
| `.s-split` | `[mode=toggle]` | No | Toggle split-stack cloning. Accepts `on`, `off`, or `toggle`. |

Boolean toggle commands also accept `1`/`true` for on and `0`/`false` for off.

## Building from Source

Copy the example environment file:

```bat
copy .env.example .env
```

Edit `.env` and set `VRISING_GAME_DIR` to the V Rising directory that contains the local `BepInEx` and `BepInEx_Server` folders:

```text
VRISING_GAME_DIR=C:\path\to\VRising
```

Build the default Debug configuration:

```powershell
.\build.cmd
```

The DLL is produced at `src\SlavaTweaks\bin\Debug\net6.0\SlavaTweaks.dll`.

Build the Release configuration with:

```powershell
.\build.cmd Release
```

The Release DLL is produced at `src\SlavaTweaks\bin\Release\net6.0\SlavaTweaks.dll`.

After a successful build, the project automatically copies `SlavaTweaks.dll` and its PDB, when present, to:

```text
<VRISING_GAME_DIR>\BepInEx\plugins\SlavaTweaks
```
