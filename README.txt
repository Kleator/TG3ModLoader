TG3 ModLoader - play several mods for The Guild 3 together
==========================================================
Updates, help and source code: https://github.com/Kleator/TG3ModLoader

WHAT IT DOES
------------
The official Mod Launcher of The Guild 3 can only start ONE gameplay mod at a time: every gameplay
mod contains all of the game's roughly 2000 script files, and the launcher stops as soon as two
mods contain the same file ("error copying mod").

The ModLoader looks at what each of your mods really changes compared to the original game and
combines all these changes into one mod called "MergedMod". If two mods change different things in
the same file, both changes are kept. The official Mod Launcher then starts this one mod.

QUICK START
-----------
1. Subscribe to "TG3 ModLoader" and to the mods you want in the Steam Workshop.
   (Downloaded it from GitHub instead? Put the TG3ModLoader folder into
   ...\steamapps\workshop\content\311260\, next to the numbered folders of your mods.)
2. Start TG3ModLoader.exe:
   - From the Steam Workshop: open the official Mod Launcher, select "TG3 ModLoader" and click
     "Mod files", then double-click TG3ModLoader.exe. On the first start the ModLoader offers to put
     a shortcut on your desktop. Leave "TG3 ModLoader" itself switched off in the Mod Launcher - it
     is a program, not a game mod.
   - From GitHub: ...\steamapps\workshop\content\311260\TG3ModLoader\TG3ModLoader.exe
3. "Your mods": tick the mods you want to play with and drag them into order (or use the arrows
   that appear when you point at a mod). The mod at the TOP wins when two mods change the same
   setting.
4. Click "Combine & Play". The ModLoader combines your mods, prepares the official Mod Launcher and
   opens it - just click "Play" there.
   Maps don't need combining: switch them on in the Mod Launcher as usual.
5. Next time the big button simply says "Play" if nothing has changed.

THE WINDOW
----------
* The box at the top always tells you what to do next:
    "Ready to play" (green)          everything is combined
    "Please combine again" (yellow)  your selection, the order, a conflict choice or a mod update
                                     changed since the last combine - click "Combine & Play"
* "Your mods"  all mods with a short summary each: how many game files it changes and how many
               conflicts it wins. Right-click a mod to open its folder or its Steam Workshop page,
               or to move it to the top or bottom.
* "Conflicts"  settings that more than one of your mods change (see below).
* "Activity"   what the ModLoader did, step by step (handy when you ask for help).
* "Report"     opens a page that sums up your last combine: your mods, the conflicts and notes.
* "More"       test the game, rescan the mods, open folders, create a desktop shortcut, remove
               the ModLoader from the Mod Launcher, this guide and the project page.
* Light or dark: the window follows the light/dark mode of Windows automatically.
* Keyboard: Ctrl+1/2/3 switch tabs, Space ticks the selected mod, Alt+Up/Down moves it,
  F1 shows help, F5 rescans the mods.

CONFLICTS - WHEN TWO MODS CHANGE THE SAME SETTING
-------------------------------------------------
Most changes of different mods don't get in each other's way. A conflict only happens when two
mods change the SAME setting to different values - for example one mod sets a price to 100 and
another one to 200. The game can only use one value:
* By default the value of the mod higher in your list is used.
* On the "Conflicts" tab you can pick the value yourself with one click: the value of another mod,
  the value of the original game, or your own value. Then combine again.
* Only that one setting is affected - all other changes of both mods are still used.

GOOD TO KNOW
------------
* Combine again after a mod was updated in the Steam Workshop - the ModLoader tells you when.
* Savegames: the game shows a mod id in the main menu ("Mod: XXXXXXXX") and keeps the savegames of
  each mod id in its own folder (below "Saved Games\Guild3\<SteamID>\"). The same mods in the same
  order always give the same id. If you change your selection, your older savegames are in the
  folder of the previous id.
* Multiplayer: all players must combine the same mods in the same order (same mod id in the main
  menu).
* If a mod contains a mistake of its own (a syntax error), the ModLoader points it out. Such
  mistakes are there without the ModLoader too; the ModLoader does not change them.
* "More > Test the game" starts the game with your combined mods, waits for the main menu, checks
  for script errors and crashes and closes the game again.

WHAT CAN BE COMBINED
--------------------
* Game scripts (.oc, .oo, .inc) - down to single values, list entries (e.g. unlocks), objects,
  actions and functions
* Texts in all languages (.loo) - all new texts are kept
* Screen layouts (.Slate) and other text files - line by line
* Pictures, sounds, models - taken over; only if several mods replace the SAME file does the order
  of your list decide
* New files of a mod (new actions, items, icons ...) are simply added
* Mods with a map AND gameplay changes - the gameplay changes are combined, the maps are copied
  along
* Map-only mods don't need the ModLoader - switch them on in the Mod Launcher; they work together
  with "MergedMod"

TROUBLESHOOTING
---------------
* The ModLoader does not seem to start: its window appears within a few seconds and shows "Looking
  for your mods..." while it reads your mod folders. Right after starting Windows this can take a
  while if your games are on a hard disk. If no window appears at all, please report it (see the
  last point).
* The Mod Launcher says "Error copying / conflicting mod": a gameplay mod is switched on in the
  launcher next to "MergedMod". Tick it in the ModLoader and combine again (the ModLoader then
  switches it off in the launcher), or switch it off in the launcher yourself.
* The game crashes while loading: use "More > Test the game" and read the notes in the report. A mod
  with a broken script, or file paths with 260 or more characters (very deep folders), make the
  game crash - the ModLoader warns about both.
* A change of a mod is missing in the game: combine again after Workshop updates, and look at the
  "Conflicts" tab - another mod may change the same setting.
* Reporting a problem: write in the comments of the ModLoader in the Steam Workshop or open an issue
  at https://github.com/Kleator/TG3ModLoader/issues, and add the file ModLoader.log - and
  ModLoader-error.log, if there is one. Both are in the folder with your settings ("More > Open the
  settings and log folder", or see FILES below).

STEAM DECK AND LINUX (EXPERIMENTAL)
-----------------------------------
The ModLoader is a Windows program. On the Steam Deck and on Linux it can only run through Proton,
in the same Proton prefix as the game, with Microsoft .NET Framework 4.8 installed there. This has
NOT been tested yet - the steps below are a starting point, and the official Mod Launcher has to
work on your system as well. If you try it, please tell us in the comments whether it worked.
1. Start The Guild 3 through Steam once, so that its Proton prefix exists.
2. Install Protontricks (Steam Deck: Desktop Mode > Discover > "Protontricks"). If your games are on
   an SD card, allow Protontricks to read it (once, in Konsole):
     flatpak override --user --filesystem=/run/media com.github.Matoking.protontricks
3. Install .NET Framework 4.8 into the game's prefix (this takes a while):
     flatpak run com.github.Matoking.protontricks 311260 dotnet48
4. Start the ModLoader in the game's prefix. Use the path of YOUR TG3ModLoader.exe - it is in a
   folder below steamapps/workshop/content/311260/ (internal storage:
   /home/deck/.local/share/Steam/steamapps/..., SD card: /run/media/<card>/steamapps/...):
     flatpak run --command=protontricks-launch com.github.Matoking.protontricks --appid 311260 "<path to TG3ModLoader.exe>"
5. Tick and order your mods, click "Combine only" and close the ModLoader.
6. Start The Guild 3 in Steam with the Mod Launcher (Steam asks which launch option to use) and
   click "Play" there - "MergedMod" is already switched on.
Without Flatpak the commands are: protontricks 311260 dotnet48
                                  protontricks-launch --appid 311260 "<path to TG3ModLoader.exe>"

FILES
-----
Next to TG3ModLoader.exe - or, if you subscribed in the Steam Workshop, in
...\steamapps\workshop\content\311260\TG3ModLoader\ (Steam replaces the program's own Workshop
folder with every update, so your settings and the combined mod are kept outside of it):
MergedMod\                 the combined mod (switched on in the Mod Launcher)
ModLoader.config.json      your selection, order and conflict choices
ModLoader_Report.html      the report of the last combine
build_manifest.json        details of the last combine
ModLoader.log              what the ModLoader did since it was last opened (for problem reports)
ModLoader-error.log        details of unexpected errors (only there if one happened)
%LOCALAPPDATA%\Guild3ModLauncher\mods.yml.modloader_backup
                           backup of the Mod Launcher settings before the first change

UNINSTALL
---------
Choose "More > Remove from the Mod Launcher" (or run "TG3ModLoader.exe unregister"). This removes
"MergedMod" from the official Mod Launcher and switches your mods on there again (only one gameplay
mod, because the launcher itself cannot load more). Then unsubscribe in the Steam Workshop and/or
delete the folder ...\steamapps\workshop\content\311260\TG3ModLoader.

COMMAND LINE (for advanced users)
---------------------------------
TG3ModLoader.exe build [--mods id1,id2,...] [--all] [--import-launcher] [--no-launcher] [--launch]
                 (--mods: the first id wins conflicts)
TG3ModLoader.exe status | import-launcher | selftest | testrun [--timeout 600] | launch
TG3ModLoader.exe report [--out file.html]                                (write the report again)
TG3ModLoader.exe resolve "<file>::<location>" <modId | =value | clear>   (decide a conflict)
TG3ModLoader.exe unregister                                              (remove from the launcher)
