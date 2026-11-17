# BOXROOM Platform Icons 2.3.2

## Added

- Registers included platform artwork as native BOXROOM icon presets instead of replacing genre icons.
- Loads player-supplied PNG, JPG, and JPEG icons from `UserData/BoxroomPlatformIcons/Icons`.
- Adds a final **+** tile to the native icon picker that opens the custom-icon folder.
- Refreshes custom-icon entries whenever the picker is reopened.

## Fixed

- Composites transparent and semi-transparent custom artwork onto the included icons' purple backing.
- Rebuilds mipmaps after compositing so angled and distant cases do not show stale transparent-black backgrounds.
- Prevents the **+** action tile from being saved as a game icon.

## Changed

- BOXROOM now owns per-game selection and persistence through `IconPresetId`.
- Original genre icons and BOXROOM's built-in presets remain available.
- Removed the legacy `meta.helper.json` platform-selection path and Newtonsoft.Json dependency.
