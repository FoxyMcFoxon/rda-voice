# RDA Voice 0.7.29 for Garry’s Mod

Hold your normal voice key near Dr. Grace Augustine and ask **“Grace, tell me about Pandora.”** You can also talk to Parker and Quaritch, give orders to soldiers or direct an AI pilot. In the Windows app, open **Commands** to browse 69 entries and see ways to phrase each one.

The gameplay addons are distributed separately. You need access to **RDA NextBots and Vehicle Crews** for NPC interactions and **RDA Tactical Map and Command** for squad orders. Use version 0.7.29 of the gameplay addons for the full set of conversations.

## Choose a download

| Where you play | What you need | First step |
| --- | --- | --- |
| A server with speech enabled | No player download | Choose **Enable voice recognition on this server** in **Voice & subtitles → Microphone**. |
| Single-player or a server without recognition | [Windows app ZIP](https://github.com/FoxyMcFoxon/rda-voice/releases/download/v0.7.29/RDA_Voice_Windows_v0.7.29.zip) | Extract the ZIP, run **RDA Voice.exe** and try **Test microphone** before opening the game. |
| You host a dedicated server | [Server addon ZIP](https://github.com/FoxyMcFoxon/rda-voice/releases/download/v0.7.29/RDA_Server_Voice_v0.7.29.zip) | Follow the [server guide](Server_setup.md) for the required native module, English model and voice channel settings. |

[Release notes and downloads](https://github.com/FoxyMcFoxon/rda-voice/releases/latest) · [SHA-256 checksums](SHA256SUMS.txt) · [Command list](Commands.tsv)

**Upgrading a server from 0.7.17?** Update the gameplay addons for Grace. You can keep your current bridge, speech model and configuration. The 0.7.29 server download updates the setup guide and the message players see when they opt in.

The server ZIP includes the RDA bridge and configured Auris base Lua. Use the packaged folders for installation. Auris temporarily buffers game voice on the server. Review the [server guide](Server_setup.md) for disclosure, player opt-in and channel policy before enabling it.

![Monitor showing nearby listeners and the microphone test](RDA-Voice.png)

## Windows player guide

Use your usual Garry’s Mod voice key to give your squad an order, address one or more nearby soldiers, direct an AI pilot or ask Dr. Grace Augustine, Parker Selfridge or Colonel Quaritch a question. Your normal game voice channel stays active, so other players can still hear you according to the server's rules. Use the quick wheel or type if you prefer.

## Test your microphone before launching the game

1. Open **RDA Voice.exe** and pick your microphone in the **MIC** dropdown on **Monitor**. Click **Test microphone**. Keep the window active. You don't need to hold a key.
2. Watch the input meter and say **“Squad”**. Wait for **Squad heard. No order sent.** Then click **Test again** to try another phrase such as “Colonel, how are you?”, “Parker, how are you?”, “Pilot, take off” or “Squad, hold off”.
3. Check the listener and recognized words. Click **Test again** to try another phrase. The test stops when it recognizes a complete phrase or after eight seconds. If you see tentative words you can try again while the timer is running. Click **Cancel test**, press **Esc**, switch to **Commands** or leave the window to cancel.

- **Phrase recognized** shows a command or addressed question that passed the local matching checks. The test cannot give orders, fly a vehicle or make an NPC speak.
- **Test phrase heard** means the final transcript matched a practice phrase or the words of a command that didn't pass all the checks for gameplay. “Squad” and “Squad, hold off” are checks only. In game, saying either on its own with your squad nearby gives feedback on release and never issues an order. To tell them to wait or follow, say “Squad, hold position” or “Squad, on me” in one phrase.
- **Sound detected** shows possible words, if available. The final transcription didn't match a supported phrase.
- **No voice detected** means no clear input arrived. Check the meter, physical mute switch and selected input.

The test uses your selected microphone, the local English recognizer and the app’s built-in phrases. It sends nothing to the game and saves no audio. It does not test the game’s voice key, nearby listeners, player names, command permissions or server recognition.

**The dropdown shows the Windows recording volume.** The moving meter and final peak show the actual signal. A peak of 0 means no measurable signal. The peak is independent of speech recognition. If the meter moves and no command matches, compare the possible words with the examples and speak in English. A virtual input can change what Windows hears. Try the physical microphone directly.

The same input applies to local gameplay. You can switch back to **Default** at any time. The app remembers your choice under **%LOCALAPPDATA%/RDA Voice/input.txt**. It leaves Windows and GMod routing alone. If a chosen device disappears, select another one manually.

If the meter stays flat, check the selected input device, physical mute switch and Windows microphone access for desktop apps. If the meter moves but the phrase is missed, try an example under **Commands**.

## Pick one way to play

**Server voice enabled** — Follow the server’s opt-in instructions. Leave this desktop app closed if your server recognizes speech for you.

**Local voice on Windows** — Run this optional app on the PC where you play. It requires the Windows English desktop speech recognizer. For Grace, use NextBots and RDA Voice 0.7.29 or newer. Quaritch requires NextBots 0.7.23 or newer. Earlier addons from 0.7.17 still support Parker and AI pilots. Add Tactical Map for squad and small-group orders.

1. Extract **RDA_Voice_Windows_v0.7.29.zip** to a folder outside the game. Run **RDA Voice.exe** and leave it open or minimized. No administrator privileges or system startup task are needed.
2. Open **Q → RDA SEC-OPS → RDA Tactical → Voice & subtitles → Microphone**. Enable **Use RDA Voice on this PC**. With only NextBots, look under RDA NextBots instead.
3. Return to the game and move into speaking range with a clear line of sight. For orders, lead or select a squad you can command.
4. Hold your regular **GMod voice-chat key**, wait a beat for the voice indicator, say one phrase, then release. Keep it under ten seconds. There is no separate order key.

**Quick check** — Stand close to Parker and hold your game voice key. Say “Parker, how are you?” and release. Look for Listening, followed by Heard and the words recognized. If the game reports no nearby listener, get closer. If the game is waiting for RDA Voice, check the Monitor tab. Press E for a voiced conversation at any time, scroll through replies and press E to choose. Reload closes the choices.

## Find a voice command

Open **Commands** in RDA Voice. Search for a word like **land**, **formation** or **protect**, then choose **Squad**, **Individuals**, **Pilots**, **Parker**, **Quaritch** or **Grace** to narrow the results. **All** shows the complete list. You can browse it even when the game is closed.

- Click a row to see when to use the command, how to aim and other accepted phrases. Clicking never sends an order.
- Scroll with the mouse wheel or Page Up and Page Down. Use the up and down arrows to select a row and Enter to expand or collapse it.
- Press **Ctrl+F** to search. **Esc** clears a search, then returns to **Monitor**. **Ctrl+Tab** switches tabs. These shortcuts only work inside this window.
- Switch back to the game before speaking.

![Searchable command groups for squads, pilots and nearby characters](Commands.png)

![Grace questions about the Avatar Program, Pandora and wildlife](Grace.png)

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
| Quaritch | “Colonel, what are my orders?”, “Quaritch, tell me about Pandora”, “Colonel, tell me a joke”, “Colonel, thank you” |
| Parker | “Parker”, “Selfridge”, “Parker, where are the trucks?”, “Mr. Selfridge, are we making money?” |
| Grace | “Grace, tell me about Pandora”, “Grace, how does the Avatar Program work?”, “Grace, tell me about the wildlife” |

Start one-word orders with **Squad** or **Team**. A bare “stop” or “hold” is ignored. To address just part of your squad, look at the first soldier as you press the voice key. Say **you**, **you two**, **you three** or **you four**, then aim at the destination or target as needed. Only commands in **Individuals** can go to a smaller group. Start every pilot order with **Pilot**. For “Pilot, land there”, aim at the landing site. “Pilot, land here” asks to land below the aircraft.

Address one authorized, AI-crewed aircraft from a clear position within 400 game units or from one of its passenger seats. The pilot refuses unavailable actions. This does not give you control of aircraft flown by another player.

For gas and flame orders, aim at a hostile NPC. Include an assault soldier, support gunner or breacher with a clear line of sight. The Avatar weapon pack must be mounted. Gas briefly slows hostile NextBots and makes standard NPCs cower. The flame command uses the RDA flame rifle for a short burst. The two orders have separate range requirements and share a cooldown per specialist.

Use direct phrases to help the recognizer distinguish orders from conversation. Keep unaddressed conversations separate from orders. Speech recognition can make mistakes.

Stand close to the person you want to speak to. For the Colonel, start with **Colonel**, **Quaritch**, **Miles Quaritch** or **Colonel Quaritch**. Try “Colonel, how are you?” in **Test microphone** first. A match displays **Quaritch**. The test won’t send anything to your game. Use **Colonel** if Windows struggles with the surname. “Colonel, what about Parker?” goes to Quaritch even when both men are nearby.

For Parker, begin with **Parker** or **Selfridge**. A recognized question stays in the conversation even if it mentions a squad order. Parker replies using available recordings and game state. Normal typed chat near him still works. For remote ATC and base requests, use the existing radio controls or your server’s chat commands.

For Grace, start with **Grace** or **Doctor Augustine**. Try “Grace, tell me about Pandora” under **Test microphone**. In the game, stand close and face her, then use your voice key or type in normal chat. Nearby players may hear her answer. To ask privately, press **E**, scroll to your question and press **E** again. Asking about the Avatar Program explains the link. To send her into a link bed, choose **Use a link bed** in the lab.

The server checks whether listeners are close enough and whether you have permission to issue an order. Seeing a recognized phrase in the app does not guarantee that the server accepted it.

## Reading the display

- **Waiting for Garry’s Mod** means the game is closed or another window has focus. Clicking the desktop app itself takes focus away from the game.
- **Voice link inactive** means the game is in focus but there is no recent local session. Load a map, check the addon versions and verify the Q menu option.
- **No one in earshot** means there is no eligible nearby listener. Close the game menu or chat box, move closer and check squad leadership.
- **Ready to talk** shows the listeners and your current game voice key where available.
- **Listening** shows a live microphone meter. Finish speaking and release the game voice key.
- **Voice unavailable** means the default recording device or Windows English speech engine needs attention. Check the Windows desktop microphone permission and English speech language, then reopen the app.

## Privacy and troubleshooting

The app opens your selected microphone only when you start a local test or use your game voice key near an eligible listener. The app does not poll keyboard or mouse buttons. Losing focus, changing sessions, leaving hearing range or exceeding ten seconds cancels the request. Release the key and press again after the game is ready.

Speech recognition runs locally. The app has no network connection, saves no audio files and never types into chat. It passes only recognized orders or addressed questions to the game. Unmatched speech is discarded. Normal Garry’s Mod voice transmission is independent of this app.

The addon and app exchange a short-lived session identifier and timestamps, limited readable names and callsigns, your current voice bind, voice activity and eligible listener type, status and the latest accepted phrase under **garrysmod/data/rda_voice_716**. The session normally clears on disconnect or when you disable local voice. Close the app to stop using it. It does not start with Windows.

## Source and credits

The source includes **RdaVoice.cs**, **Display.cs**, **MicChoice.cs**, **MicInput.cs**, **Commands.tsv** and **build.ps1**. Run the build script from its folder in PowerShell on Windows with .NET Framework 4.8, the desktop speech engine and an English speech recognizer. It embeds the command list and icon in the executable, writes UI previews to **bin/previews**, and runs synthetic English tests without a microphone. Recognition quality depends on your installed English voice and recognizer.

The header uses the RDA Tactical interface’s [RDA vector](https://commons.wikimedia.org/wiki/File:Resources_Development_Administration_(RDA).svg) by Cody escouade delta / Maxinvestigator (2017), adapted to the addon colors. This is an unofficial fan project.
