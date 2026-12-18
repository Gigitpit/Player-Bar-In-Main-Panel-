# PlayerBarInMainPlayer

PlayerBarInMainPlayer is a MusicBee panel plugin that places a customizable player bar in the main player panel. It also integrates Equaliser, Output Device, and Loudness controls into the player bar.

## Features

- Customizable player bar with playback controls, volume, rating, and progress.
- Integrated Output Device and Equaliser/Preset buttons, with a configurable section width, button appearance, and spacing.
- Integrated Loudness controls.
- Optional custom icon colours for individual player-bar buttons.
- Saveable settings profiles and support for custom icons.

## Output Device and Preset buttons

In the settings for the combined **Output Device + Equaliser** player-bar section:

- **Output Device button width** sets the Output Device button's share of the available section width. The Preset button automatically fills the remaining width.
- **Output Device icon stretch horizontally** and **Output Device icon stretch vertically** adjust the icon's proportions independently.
- The Output Device button displays its icon only; it has no text display option.
- The Equaliser/Preset button also displays its icon only; its content selector and text-size setting are removed.

The overall section width and the gap between its two buttons can be adjusted separately.

## Build

The project targets .NET Framework 4.8 and uses Windows Forms. Build `PlayerBarInMainPlayer.csproj` with an MSBuild installation that supports .NET Framework 4.8.

## Plugin data

Plugin settings and generated data are stored in a `PlayerBarInMainPlayer` folder beside the plugin assembly. Existing `NowPlayingSection` settings are migrated automatically. The folder can contain settings files, logs, custom icons, and saved profiles.
