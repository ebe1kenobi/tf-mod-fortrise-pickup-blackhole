# BlackHole

![compil4](https://github.com/user-attachments/assets/ee5d1adf-068e-40b6-bc7c-eb223bd76a11)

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

Press the **left upper shoulder** (Alt2) on that variant to open the mod's
settings right there, without leaving the variants screen. Whatever you change is
written to disk when the window closes.

> All my mods declare the same `Header` (`EBE1 MODS`), so their variants are
> grouped into a **single column** of the variants screen instead of one column
> per mod.

<img width="666" height="444" alt="image" src="https://github.com/user-attachments/assets/e8c220bc-f67d-4220-969e-b71f4d1b1489" />

<img width="805" height="223" alt="image" src="https://github.com/user-attachments/assets/0db5758c-8e6b-4b2e-82f6-120ef3ea54e6" />

<img width="828" height="593" alt="image" src="https://github.com/user-attachments/assets/de309be2-251c-4abb-a692-b9a369ff8496" />


## Settings

| Setting | Purpose |
|---------|---------|
| Pickup activated even when variant is not selected | spawn the pickup even when the variant is unticked |
| Periodicity | `Normal` (the game draws it) or `Test` (forced into the chests, for trying it out) |
| Treasure rate | how often it turns up, from `0.001` (as rare as the Chaos Orb) to `20.000`. The labels name the game items sharing that rate, which says more than a number |
| Random teleportation | random destination instead of a fixed one |
| Attraction radius | radius within which players are pulled in |
| Attraction force | strength of the pull |
| Teleport radius | how far the player is thrown |

## How the pickup reaches the chests

Registering a pickup only makes it *exist*: FortRise widens the treasure tables,
but the new entry stays at zero and the pickup never drops. What puts it in the
draw is an `ITowerHook`, whose `VersusTowerTreasurePatch` runs inside the
`TreasureSpawner` constructor - once per match, after the variants are set.

The weight the game draws on is `units x Chance`. `Chance` is declared when the
pickup is registered and is fixed at **0.001** here - the lowest rate in the game,
the one the Chaos Orb uses. The setting counts those units, which is how a rate
below 1 is reachable at all: the API only adds integers.

The upside over writing into `TreasureRates` directly: the game's weighted draw
still applies afterwards, so variant exclusions, the tower's item set and arrow
shuffle are all respected, and several chests can hold it.

## Settings from the variant screen

Every setting below is also reachable **without leaving the versus screen**: highlight
this mod's variant box and press the **left upper shoulder** (`Alt2`). A small window
opens on the settings that matter, and the button is announced in the guide at the
bottom.

Changes are written to disk immediately. FortRise only saves settings when leaving its
own Options menu, so a value changed here - or right before quitting - used to be lost.

> The window recognises its own box by the label the game *displays*, ignoring case and
> spaces. Comparing it letter for letter with the registered name never matched: the game
> shows variant titles in **capitals** (`BLACKHOLE` for `BlackHole`), and the failure was
> completely silent - no sound, no message, nothing.
>
> It is also re-anchored on the camera every frame. Menu entities live on a layer that
> **scrolls**, so a window placed at a fixed position stayed where the list was when it
> opened - drawn, but above the visible area as soon as you had scrolled down.

## Build / deployment

| Script | Purpose |
|--------|---------|
| `script/release.bat` | build, then assemble into `release/` |
| `script/deploy.bat` | copy `release/` into the TowerFall `Mods` folder |
| `script/release_deploy.bat` | both, one after the other |

Paths (game folder, module name) are set in `script/config.bat`.
