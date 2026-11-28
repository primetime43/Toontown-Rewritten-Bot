# Toontown-Rewritten-Bot

> [!WARNING]
> Toontown Rewritten prohibits third-party programs that automate gameplay. Using this bot can
> result in penalties, including account or Toon stat action. Randomized timing or cursor movement
> does not make automation undetectable or safe. Use is entirely at your own risk.

Table of Contents

- [Toontown-Rewritten-Bot](#toontown-rewritten-bot)
  - [Features](#features)
  - [Images of 2.2.1](#images-of-221)
  - [Requirements](#requirements)
  - [Previous Releases](#previous-releases)

## Features
- **Fishing** - Auto-cast with fish shadow detection using computer vision, sell cycles, multiple location support, and a real-time overlay showing fish caught and cast count.
- **Golfing** - Automated golf with automatic course detection and custom action support. Consistently score under par or achieve hole-in-ones.
- **Gardening** - Watering, planting, and removing plants.
- **Doodle Training** - Automated trick training for your doodle.
- **Keep Awake** - Prevents AFK timeout when you're away from your PC.
- **Custom Action Management** - Create and manage custom actions for fishing, golfing, and gardening directly within the application without modifying source code.
- **Configurable Game Controls** - Remap the movement and jump keys (forward, reverse, left, right, jump) to match your in-game TTR bindings so automation works with custom keyboard layouts.
- **Background Mode** - Run fishing and doodle training while the game window is unfocused, so you can use your PC for other things while the bot works.
- **Hotkey Controls** - Global hotkeys to pause (F11) and stop (F12/Esc) the bot from anywhere, even when the game window is focused.
- **Settings & Preferences** - Each game profile saves preferences under `%LOCALAPPDATA%\Toontown-Rewritten-Bot`, so new versions can load them from any folder. To bring preferences over on your first upgrade, run the new executable in the old bot folder once or copy the old `user_preferences.json` to the same relative location in the new folder before launching. Use the in-app Settings tab to view, save, reset, and edit preferences.
- **Logging & Log Viewer** - Per-session log files with a built-in live log viewer (level and category filtering) for monitoring and troubleshooting.

## Images of 2.2.1:
<details>
  <summary>Click to view screenshots of version 2.2.1</summary>
<img width="622" height="452" alt="image" src="https://github.com/user-attachments/assets/8cb1f633-c462-4922-8914-dcde421f7841" />
<img width="622" height="452" alt="image" src="https://github.com/user-attachments/assets/1a109cb1-8acd-4dcc-a541-663eaae13237" />
<br> Calibrate the color of the pond & fish shadows for the bot to find
<img width="886" height="693" alt="Pond_Color_Calibration_v2 0 0" src="https://github.com/user-attachments/assets/e3e00a8a-5919-463e-b46f-20484ec0d6e3" />
Adjust the bot's scan area for fish in the pond
<img width="1920" height="1035" alt="Fishing_Scan_Area_v2 0 0" src="https://github.com/user-attachments/assets/f1f19675-0eee-4a07-bbca-b7e16962a956" />
Bot's scan area for fish
<img width="1920" height="1033" alt="Fishing_Example_v2 0 0" src="https://github.com/user-attachments/assets/54f076ea-9fb7-46a7-a4ff-4fbf85cbe22a" />
</details>

## Requirements
- Windows 10/11 (64-bit)
- No .NET installation required - the executable is self-contained

## Images of fishing in 2.0.0:
<details>
  <summary>Click to view screenshots of version 2.0.0</summary>
<img width="622" height="452" alt="Screenshot 2026-01-06 014315" src="https://github.com/user-attachments/assets/eed20fdf-1640-4ea1-8dd7-f7bb80fcf53c" />
<br> Calibrate the color of the pond & fish shadows for the bot to find
<img width="886" height="693" alt="Pond_Color_Calibration_v2 0 0" src="https://github.com/user-attachments/assets/e3e00a8a-5919-463e-b46f-20484ec0d6e3" />
Adjust the bot's scan area for fish in the pond
<img width="1920" height="1035" alt="Fishing_Scan_Area_v2 0 0" src="https://github.com/user-attachments/assets/f1f19675-0eee-4a07-bbca-b7e16962a956" />
Bot's scan area for fish
<img width="1920" height="1033" alt="Fishing_Example_v2 0 0" src="https://github.com/user-attachments/assets/54f076ea-9fb7-46a7-a4ff-4fbf85cbe22a" />
</details>
 
## Images of v1.5.0:

<details>
  <summary>Click to view screenshots of version 1.5.0</summary>
  <p>Main Window</p>
  <img src="https://github.com/primetime43/Toontown-Rewritten-Bot/assets/12754111/ef6d4f6f-03b9-45dd-941f-750059aca3c3" alt="Main Window">
  <p>Fishing Window</p>
  <img src="https://github.com/primetime43/Toontown-Rewritten-Bot/assets/12754111/8dd657a9-c405-4679-8508-399c94cfb64c" alt="Fishing Window">
  <p>Gardening Window</p>
  <img src="https://github.com/primetime43/Toontown-Rewritten-Bot/assets/12754111/5bd5fb0f-2866-43a1-a9d7-4fe44063effe" alt="Gardening Window">
  <p>Golf Window</p>
  <img src="https://github.com/primetime43/Toontown-Rewritten-Bot/assets/12754111/db7ed6a1-b347-4364-894a-88dad8484b54" alt="Golf Window">
  <p>Doodles Window</p>
  <img src="https://github.com/primetime43/Toontown-Rewritten-Bot/assets/12754111/e22084c8-2014-4ee3-931a-eaada64550fa" alt="Doodles Window">
  <p>Misc Window</p>
  <img src="https://github.com/primetime43/Toontown-Rewritten-Bot/assets/12754111/bd3c57f4-33a4-44f8-b872-1e608d800089" alt="Misc Window">
  <p>Dev Window</p>
  <img src="https://github.com/primetime43/Toontown-Rewritten-Bot/assets/12754111/5c2432f3-8306-4a5f-a428-eae2857e9295" alt="Dev Window">
</details>

## Images of v1.4.0:

<details>
  <summary>Click to view screenshots of version 1.4.0</summary>
  <p>Main Window</p>
  <img src="https://github.com/primetime43/Toontown-Rewritten-Bot/assets/12754111/3e676525-ae9d-4ea8-acd0-14bd2544f7ef" alt="Main Window">
  <p>Fishing Window</p>
  <img src="https://github.com/primetime43/Toontown-Rewritten-Bot/assets/12754111/554975ed-fed0-4181-9493-b96117bd88ee" alt="Fishing Window">
  <p>Gardening Window</p>
  <img src="https://github.com/primetime43/Toontown-Rewritten-Bot/assets/12754111/8f359be8-11a8-4d2b-adb4-96004393f0dd" alt="Gardening Window">
  <p>Golf Window</p>
  <img src="https://github.com/primetime43/Toontown-Rewritten-Bot/assets/12754111/67a86468-0974-4288-9b93-01a3e877d0b2" alt="Golf Window">
  <p>Doodles Window</p>
  <img src="https://github.com/primetime43/Toontown-Rewritten-Bot/assets/12754111/ac135cdb-bdd5-4a53-aef3-e8dfd0738746" alt="Doodles Window">
  <p>Misc Window</p>
  <img src="https://github.com/primetime43/Toontown-Rewritten-Bot/assets/12754111/d4ad3434-5c37-4ff4-b58a-2d707cbd17e3" alt="Misc Window">
  <p>Dev Window</p>
  <img src="https://github.com/primetime43/Toontown-Rewritten-Bot/assets/12754111/4f4b2979-37c5-4cb6-be3d-be0e7142acc7" alt="Dev Window">
</details>

## Previous Releases:
<details>
  <summary>Click to view info about previous releases, including a video of version 1.0</summary>
  <br>
  <p>Video of the program (Version 1.0) here: https://youtu.be/V99R-XxamC0

  Changelog (older versions that aren't released in a tag on Github):
  
  Version 1.0
  - Initial Release
  
  Version 1.1
  - Added option to break out of loops such as Spam and Stay Awake by pressing the ALT key
  - Added multithreading to fishing to stop fishing anytime
  - Fixed check for fish/boot caught (thanks to henrylai)
  - Added fishing variance (thanks to henrylai)
  - Fixes to various bugs
  
  Version 1.2
  - Added Golfing Tab (thanks to henrylai for starting golfing & primetime43 completing it)
  - Added/removed multiple behind the scenes things
  - Few bug fixes
  
  Version 1.3
  - Adds Doodle Trainer (Doodle Tab)
  - Few bug fixes</p>
</details>
