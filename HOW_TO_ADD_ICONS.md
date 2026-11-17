# How to use BOXROOM Platform Icons

## Install with BoxMate

1. Open BoxMate and refresh the official BOXROOM catalogue.
2. Find **BOXROOM Platform Icons** and choose **Install**.
3. Start or restart BOXROOM.

## Choose an included icon

1. Inspect a game case.
2. Open the case options and select the icon picker.
3. Choose Steam, GOG, Epic, EA, Ubisoft, itch.io, Riot, RetroArch, Emulator, ROM, Custom, or another installed preset.

BOXROOM saves the choice through the game's native `IconPresetId`. Select the first/default tile to restore the automatic genre icon.

## Add your own icon

1. Open the case icon picker.
2. Select the final **+** tile. This opens:

   ```text
   BOXROOM\UserData\BoxroomPlatformIcons\Icons
   ```

3. Copy a PNG, JPG, or JPEG file into the folder.
4. Return to BOXROOM, close the picker, and open it again.
5. Select the new icon.

Use a square PNG with a transparent background for the best result. Transparent and semi-transparent pixels are composited onto the same purple backing as the included icons. Version 2.3.2 also rebuilds the mipmaps so the purple remains visible on angled and distant cases.

## Stable filenames

The filename becomes part of the saved preset ID. For example, `PlayStation 2.png` becomes a namespaced ID similar to `boxroom-platform-icons.user.playstation-2`.

- Replacing the image while keeping its filename preserves selections after restarting BOXROOM.
- Renaming or deleting it makes affected games fall back to their normal genre icon.
- Restoring the original filename restores those selections.
- Files whose names simplify to the same ID are treated as duplicates; the later file is skipped and a warning is written to the MelonLoader log.

## Troubleshooting

### The icon does not appear

Close and reopen the icon picker. If the same filename was already loaded and only its contents changed, restart BOXROOM.

### The image has a black rectangle

Confirm that Platform Icons 2.3.2 or newer is installed, then restart BOXROOM so the corrected texture and mipmaps are rebuilt.

### The case returned to its genre icon

The selected custom file is missing or was renamed. Restore it using the same filename or choose another icon.

### The + tile closes the picker

That is expected. The operating system folder opens separately. Add the image, return to BOXROOM, and reopen the picker.

Custom icons are additive. The mod does not replace BOXROOM's original genre icons or built-in presets.
