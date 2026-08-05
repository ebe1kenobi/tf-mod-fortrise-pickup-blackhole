# BlackHole

Adds a pickup that spawns a black hole: it pulls nearby players in, then
teleports them. Radius, pull strength and teleport distance are adjustable.

A mod for **FortRise 5** (>= 5.3.3). The FortRise 4 version (`tf-mod-fortrise-pickup-blackhole`) is no longer maintained: fixes and new features only land in this repository.

## Installation

1. Install FortRise 5 and start the game through `FortRise.exe`.
2. Copy `release/blackhole` (or the shipped folder) into `<TowerFall>/FortRise/Mods/`.

Settings are under **Options > Mods > BlackHole**.
Data and log files live in `<TowerFall>/FortRise/Saves/BlackHole/` and `<TowerFall>/FortRise/Logs/`.

## Usage

Tick the **BlackHole** variant on the versus variants screen, or turn on the
"Pickup activated even when variant is not selected" setting.

> All my mods declare the same `Header` (`EBE1 MODS`), so their variants are
> grouped into a **single column** of the variants screen instead of one column
> per mod.

## Settings

| Setting | Purpose |
|---------|---------|
| Pickup activated even when variant is not selected | spawn the pickup even when the variant is unticked |
| Periodicity | `Normal` (random roll) or `Test` (every level) |
| Treasure Rate 1 chance on N | spawn odds: 1 chance in N |
| Random teleportation | random destination instead of a fixed one |
| Attraction radius | radius within which players are pulled in |
| Attraction force | strength of the pull |
| Teleport radius | how far the player is thrown |

## Build / deployment

| Script | Purpose |
|--------|---------|
| `script/release.bat` | build, then assemble into `release/` |
| `script/deploy.bat` | copy `release/` into the TowerFall `Mods` folder |
| `script/release_deploy.bat` | both, one after the other |

Paths (game folder, module name) are set in `script/config.bat`.
