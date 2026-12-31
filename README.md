# RDA Voice 0.7.17 for Garry’s Mod

Use the regular game voice key near your squad, your AI pilot or the administrator. Open the searchable Commands tab in RDA Voice for examples. The matching RDA NextBots and Tactical addons are distributed separately. You need access to those addons to use voice gameplay.

| Who | Download | Setup |
| --- | --- | --- |
| Players on a server with speech enabled | No app required | Enable voice recognition on this server in the Voice & subtitles panel |
| Server owners | [Server addon ZIP](https://github.com/FoxyMcFoxon/rda-voice/releases/download/v0.7.17/RDA_Server_Voice_v0.7.17.zip) | [Server setup and dependencies](Server_setup.md) |
| Players using local recognition | [Windows app ZIP](https://github.com/FoxyMcFoxon/rda-voice/releases/download/v0.7.17/RDA_Voice_Windows_v0.7.17.zip) | Extract and run **RDA Voice.exe** |

![RDA Voice Windows interface preview with a nearby listener](RDA-Voice.png)

![Commands tab showing pilot landing orders and other ways to ask](Commands.png)

[All releases](https://github.com/FoxyMcFoxon/rda-voice/releases) · [SHA-256 checksums](SHA256SUMS.txt)

The server ZIP includes the RDA bridge and configured Auris base Lua. Download the matching native module and English model separately as described in the server guide. Auris temporarily buffers game voice on the server. Use this addon only on servers with clear disclosure, player opt-in and channel rules. The two standalone Lua files here are source references. For installation use the packaged files with the correct folder structure.

## Player guide

Use your usual Garry’s Mod voice key to give your squad an order, address one or more nearby soldiers, direct an AI pilot or ask Parker a question. Your normal game voice channel stays active, so other players can still hear you according to the server's rules. Use the quick wheel or type if you prefer.

## Pick one way to play

**Server voice enabled** — Follow the server’s opt-in instructions. Leave this desktop app closed if your server recognizes speech for you.

**Local voice on Windows** — Run this optional app on the PC where you play. It works with the 0.7.17 RDA addons and the Windows English desktop speech recognizer. Use matching NextBots for Parker and AI pilots. Add Tactical Map for squad and small-group orders.

1. Extract **RDA_Voice_Windows_v0.7.17.zip** to a folder outside the game. Run **RDA Voice.exe** and leave it open or minimized. No administrator privileges or system startup task are needed.
2. Open **Q → RDA SEC-OPS → RDA Tactical → Voice & subtitles → Microphone**. Enable **Use RDA Voice on this PC**. With only NextBots, look under RDA NextBots instead.
3. Return to the game and move into speaking range with a clear line of sight. For orders, lead or select a squad you can command.
4. Hold your regular **GMod voice-chat key**, wait a beat for the voice indicator, say one phrase, then release. Keep it under ten seconds. There is no separate order key.

**Quick check** — Stand close to Parker and hold your game voice key. Say “Parker, how are you?” and release. Look for Listening, followed by Heard and the words recognized. If the game reports no nearby listener, get closer. If the game is waiting for RDA Voice, check the Monitor tab. Press E for a voiced conversation at any time, scroll through replies and press E to choose. Reload closes the choices.

## Find a voice command

Open **Commands** in RDA Voice. Search for a word like **land**, **formation** or **protect**, then choose **Squad**, **Individuals**, **Pilots** or **Parker** to narrow the results. **All** shows the complete list. You can browse it even when the game is closed.

- Click a row to see when to use the command, how to aim and other accepted phrases. Clicking never sends an order.
- Scroll with the mouse wheel or Page Up and Page Down. Use the up and down arrows to select a row and Enter to expand or collapse it.
- Press **Ctrl+F** to search. **Esc** clears a search, then returns to **Monitor**. **Ctrl+Tab** switches tabs. These shortcuts only work inside this window.
- Switch back to the game before speaking.

## What to say

| Nearby listener | Examples |
| --- | --- |
| Your squad | “On me”, “single column on me”, “form wedge”, “regroup on me” |
| Your squad, short orders | “Squad, hold”, “Team, stop”, “Squad, regroup” |
| Your squad, looking at a place | “Check that out”, “secure the area”, “enter the building”, “defend this position” |
| Your squad, looking at someone | “Protect that person”, “attack that enemy”, “arrest him”, “release detainee” |
| Your squad, using a name | “Protect Captain Mason” if the exact name is nearby, visible and unambiguous |
| One or more soldiers | “You, pick that up”, “you two, go over there”, “you three, hold here” |
| Your AI pilot | “Pilot, take off”, “pilot, can you open the doors?”, “pilot, land there”, “pilot, return to base” |
| An equipped specialist | “Gas those hostiles”, “burn those enemies” |
| Parker | “Parker”, “Selfridge”, “Parker, where are the trucks?”, “Mr. Selfridge, are we making money?” |

Start one-word orders with **Squad** or **Team**. A bare “stop” or “hold” is ignored. To address just part of your squad, look at the first soldier as you press the voice key. Say **you**, **you two**, **you three** or **you four**, then aim at the destination or target as needed. Only commands in **Individuals** can go to a smaller group. Start every pilot order with **Pilot**. For “Pilot, land there”, aim at the landing site. “Pilot, land here” asks to land below the aircraft.

Address one authorized, AI-crewed aircraft from a clear position within 400 game units or from one of its passenger seats. The pilot refuses unavailable actions. This does not give you control of aircraft flown by another player.

For gas and flame orders, aim at a hostile NPC. Include an assault soldier, support gunner or breacher with a clear line of sight. The Avatar weapon pack must be mounted. Gas briefly slows hostile NextBots and makes standard NPCs cower. The flame command uses the RDA flame rifle for a short burst. The two orders have separate range requirements and share a cooldown per specialist.

Use direct phrases to help the recognizer distinguish orders from conversation. Keep unaddressed conversations separate from orders. Speech recognition can make mistakes.

Begin questions with **Parker** or **Selfridge**. A recognized question stays in the conversation even if it mentions a squad order. Parker replies using available recordings and game state. Normal typed chat near him still works. For remote ATC and base requests, use the existing radio controls or your server’s chat commands.

The server checks whether listeners are close enough and whether you have permission to issue an order. Seeing a recognized phrase in the app does not guarantee that the server accepted it.

## Reading the display

- **Waiting for Garry’s Mod** means the game is closed or another window has focus. Clicking the desktop app itself takes focus away from the game.
- **Voice link inactive** means the game is in focus but there is no recent local session. Load a map, check the addon versions and verify the Q menu option.
- **No one in earshot** means there is no eligible nearby listener. Close the game menu or chat box, move closer and check squad leadership.
- **Ready to talk** shows the listeners and your current game voice key where available.
- **Listening** shows a live microphone meter. Finish speaking and release the game voice key.
- **Voice unavailable** means the default recording device or Windows English speech engine needs attention. Check the Windows desktop microphone permission and English speech language, then reopen the app.

## Privacy and troubleshooting

Only a confirmed local game voice transition within range opens the Windows input device. The app does not poll keyboard or mouse buttons. Losing focus, changing sessions, leaving hearing range or exceeding ten seconds cancels the request. Release the key and press again after the game is ready.

Speech recognition runs locally. The app has no network connection, saves no audio files and never types into chat. It passes only recognized orders or addressed questions to the game. Unmatched speech is discarded. Normal Garry’s Mod voice transmission is independent of this app.

The addon and app exchange a short-lived session identifier and timestamps, limited readable names and callsigns, your current voice bind, voice activity and eligible listener type, status and the latest accepted phrase under **garrysmod/data/rda_voice_716**. The session normally clears on disconnect or when you disable local voice. Close the app to stop using it. It does not start with Windows.

## Source and credits

The source includes **RdaVoice.cs**, **Display.cs**, **Commands.tsv** and **build.ps1**. Run the build script from its folder in PowerShell on Windows with .NET Framework 4.8, the desktop speech engine and an English speech recognizer. It embeds the command list and icon in the executable, writes UI previews to **bin/previews**, and runs synthetic English tests without a microphone. Recognition quality depends on your installed English voice and recognizer.

The header uses the RDA Tactical interface’s [RDA vector](https://commons.wikimedia.org/wiki/File:Resources_Development_Administration_(RDA).svg) by Cody escouade delta / Maxinvestigator (2017), adapted to the addon colors. This is an unofficial fan project.
