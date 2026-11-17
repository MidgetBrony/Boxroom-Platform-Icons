# BOXROOM Platform Icons

BOXROOM Platform Icons adds platform artwork to BOXROOM's built-in manual game-case icon picker. The original automatic genre icons and BOXROOM's built-in icon presets remain available.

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

## Installation

Install **BOXROOM Platform Icons** through BoxMate's official catalogue. For a manual installation, copy `BoxroomPlatformIcons.dll` into `BOXROOM/Mods/` and launch BOXROOM with MelonLoader 0.7.0 or newer.

## Selecting a platform icon

1. Inspect a game case in BOXROOM.
2. Open the case icon picker.
3. Select one of the added platform icons.

BOXROOM saves the selection using its native per-game icon preset system. Select the first/default entry in the picker to return the case to its automatic genre icon.

## Adding custom icons

Launch BOXROOM once with the mod installed, then add image files to:

```text
BOXROOM\UserData\BoxroomPlatformIcons\Icons
```

PNG, JPG, and JPEG files are supported. Square PNG files with transparent backgrounds are recommended. Transparent and semi-transparent pixels are automatically composited onto the same `#202031` purple background used by the built-in platform icons, avoiding black boxes and dark edge halos on game cases. The final **+** tile in BOXROOM's case icon picker opens this folder. Reopen the picker after adding or removing files to refresh the custom icons.

The filename becomes the icon's stable selection ID. Renaming or removing a file makes games using that icon fall back to their normal genre icon until the original filename is restored.

See [HOW_TO_ADD_ICONS.md](HOW_TO_ADD_ICONS.md) for the complete player guide and troubleshooting steps.

## Compatibility

Designed for the BOXROOM beta and MelonLoader 0.7.0. Platform icons are additive and do not replace BOXROOM's original genre icons or built-in presets.

## License

MIT

## Support

[BOXROOM Modding Discord](https://discord.gg/M2ebcaTEMe)
