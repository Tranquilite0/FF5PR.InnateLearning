# FF5PR.InnateLearning

A BepInEx plugin for FF5 which gives your party the Blue Mage's Learn ability.

## Details
* At the start of each battle, the mod checks each of your party members and adds Learn to their owned abilities if they don't already have it.

## Installation

1. If you previously installed BepInEx and have a "mono" folder in the game directory, remove the "mono" and "BepInEx" folders.
1. Download BepInEx 6.0.0-pre.2 IL2CPP build from [here](https://github.com/BepInEx/BepInEx/releases/download/v6.0.0-pre.2/BepInEx-Unity.IL2CPP-win-x64-6.0.0-pre.2.zip) and extract the content to the game directory.
    - In your steam library you can right click on the game and select `Manage->Browse local files`.
    - (It's where "FINAL FANTASY V.exe" is located).
    - Replace the files if asked.
1. Download the mod from the [Releases](/../../releases/latest) page and extract the content to the game directory.
    - Replace the files if asked.
1. On Steam Deck, add to the Steam launch options : `export WINEDLLOVERRIDES="winhttp=n,b"; %command%`
1. Run the game once to generate the config file, change the config in `(GAME_PATH)\BepInEx\config\FF5PR.InnateLearning.cfg` and restart the game.

## Notes
* After disabling/uninstalling the mod, you will need to change all of your characters to Blue Mage and back to remove the innate Learn ability.
* There's probably a more graceful way of handling this, but after hours of digging through the decompiled code,
  I still haven't found where the game actually checks to see if you have the learning ability ¯\\_(ツ)_/¯
