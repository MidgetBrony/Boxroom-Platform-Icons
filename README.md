# BOXROOM Platform Icons

BOXROOM Platform Icons replaces the genre icon shown on a game case with an icon for the game's platform. It leaves BOXROOM beta responsible for custom games, executable paths, launch arguments, and case colors.

## Included platforms

- Steam
- GOG
- Epic Games
- EA
- Ubisoft
- itch.io
- Riot
- RetroArch
- Emulator
- ROM
- Custom

Unknown platforms fall back to the Steam icon.

## Installation

1. Install MelonLoader for BOXROOM.
2. Copy `BoxroomPlatformIcons.dll` into `BOXROOM/Mods/`.
3. Launch BOXROOM.

## Selecting a platform

Create `meta.helper.json` alongside the game's BOXROOM metadata:

```text
%USERPROFILE%\AppData\LocalLow\NestedLoop\BOXROOM\steam_cache_v2\<AppId>\meta.helper.json
```

Example:

```json
{
  "Platform": "gog"
}
```

The platform value is case-insensitive. The legacy `Type` and `CaseColor` helper fields are not used by this mod.

## Compatibility

Designed for the BOXROOM beta and MelonLoader 0.7.0. Existing Steam games continue to use the Steam icon unless another platform is selected in `meta.helper.json`.

## License

MIT

## Support

[BOXROOM Modding Discord](https://discord.gg/M2ebcaTEMe)
