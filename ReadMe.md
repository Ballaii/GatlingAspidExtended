# Gatling Aspid Extended

Extended build of [GatlingAspid](https://github.com/jngo102/GatlingAspid), originally created by [@jngo102](https://github.com/jngo102).

This Hollow Knight mod makes primal aspids wield miniguns. This extended version keeps the original mod behavior and adds an in-game mod menu so the main settings can be changed without manually editing the global settings JSON.

![Gatling Aspid in-game menu](screenshots/gatling-aspid-menu.png)

## Extended Features

- Master mod toggle from the in-game mod menu
- Aspid HP setting from 0-100, where 0 keeps vanilla HP
- Crystal Shots toggle
- Grenades toggle
- Shots Per Barrage setting from 1-200
- Fire Rate setting from 1-100
- Clamped settings so invalid JSON values are forced back into supported ranges
- `ITogglableMod` cleanup support for safer in-session disabling

## Install

Download or extract the packed mod from:

```text
dist/GatlingAspidExtended-v1.1.0.0.zip
```

Then place the contained `Gatling Aspid` folder into:

```text
Hollow Knight/hollow_knight_Data/Managed/Mods/
```

Crystal Shots and Grenades use preloaded game objects, so changing those may require a restart or area reload before the new projectile type appears.

## Credits

- Original mod: [@jngo102](https://github.com/jngo102), [jngo102/GatlingAspid](https://github.com/jngo102/GatlingAspid)
- Aspid minigun sprites: [MEBI](https://twitter.com/MEBI96862134)
- Extended menu/settings build: Ballaii

This project remains under the original GPL-3.0 license.
