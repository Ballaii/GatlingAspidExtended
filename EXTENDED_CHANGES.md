# Extended Changes

This repository is an extended build of [@jngo102](https://github.com/jngo102)'s original [GatlingAspid](https://github.com/jngo102/GatlingAspid) mod.

## Added

- In-game `IMenuMod` menu entries for all main global settings
- Master `Enabled` setting
- `AspidHP` range clamped to `0-100`
- `Crystals` toggle exposed as `On/Off`
- `Grenades` toggle exposed as `On/Off`
- `ShotsPerBarrage` range clamped to `1-200`
- `FireRate` range clamped to `1-100`
- `ITogglableMod.Unload()` hook cleanup
- Screenshot and packaged install zip under `screenshots/` and `dist/`

## Fixed

- Repackaged as a replacement `Gatling Aspid` mod folder instead of a side-by-side custom folder, matching the original ModLinks entry.

## Notes

Crystal Shots and Grenades rely on preloaded game objects, so changing those settings in-game may require a restart or area reload before the new projectile type appears.
