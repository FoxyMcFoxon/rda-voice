# RDA Voice for Windows • v0.7.14

**[Download RDA Voice for Windows v0.7.14](https://github.com/FoxyMcFoxon/rda-voice/releases/download/v0.7.14/RDA_Voice_Windows_v0.7.14.zip)**  ·  [All releases](https://github.com/FoxyMcFoxon/rda-voice/releases)  ·  [SHA-256 checksums](SHA256SUMS.txt)

Download **RDA_Voice_Windows_v0.7.14.zip** under Assets for the ready-to-run app. GitHub’s automatic source archives contain the code only. You need access to the matching Garry’s Mod addons to use the app.

This optional companion runs on each player's Windows PC. Use **F8** for short English orders and your **normal Garry's Mod voice chat key** to talk to Parker. The Workshop addons still support the quick wheel, typed orders and chat if nobody installs this app.

## Getting started

1. Extract the ZIP anywhere outside Garry's Mod. Run **RDA Voice.exe** on a Windows PC with the .NET Framework desktop speech engine and an English speech recognizer. Use the same normal account as the game.
2. On the server with the updated addons, open **Q → RDA SEC-OPS → RDA Tactical → RP radio & voice**. Tick **Enable local push-to-talk**. With only NextBots, the panel is under RDA NextBots.
3. For squad orders, use both addons. Join a squad as its commander or select one squad under your control. Close the menu and give GMod focus.
4. Hold **F8** for an order. Wait for **Listening**, speak, pause briefly, then release. Each press allows up to six seconds. Choose a different F6 through F11 key in the app if your usual voice-chat bind conflicts. Use one key at a time.

## Asking Parker

Stand close to the administrator with a clear line of sight. You can look away from his face. Hold your usual GMod voice chat key, wait for the game's voice indicator, and start with his name. Try “Parker, what are we going to do about the people working at the mine?” or “Mr. Selfridge, are we on schedule?” Release the key after speaking. The companion listens for up to ten seconds per press.

**Other players can hear you according to the server's normal voice chat rules.** For a typed question, start ordinary public chat with his name.

“Hey Parker”, “Parker Selfridge” and “Selfridge” also work. His name alone is a greeting. Only speech recognized as starting with his name or a supported greeting goes to his conversation. A question about opening the gate cannot trigger a gate order. His replies depend on the available topics and information in the addon.

Questions must fit within 176 UTF-8 bytes including the “Parker ” prefix. If recognition fails or the question is too long, try a shorter sentence. Ordinary chat needs no helper.

## Phrases to try with F8

| Situation | Say |
| --- | --- |
| Follow in formation | “single column on me”, “wedge on me”, “form line”, “automatic formation” |
| Point at a place | “check that out”, “secure the area”, “enter the building”, “defend this position” |
| Point at someone | “protect that person”, “attack that enemy”, “arrest him”, “arrest her”, “release detainee” |
| Name a person | “protect Captain Mason” if that exact name is nearby, visible and unique |
| Flight deck | “Harbour tower request landing”, “Tower request landing at base”, “Tower request take off from harbour” |
| Base | “Command open the main gate”, “Command patrol east”, “Command status” |
| Face the administrator | “Parker where are the trucks”, “Parker what is the quota”, “Parker why are you playing golf” |

Server permissions still apply. The server must specifically allow taking a player into custody. It can decline an unsafe clearance or deny base access.

## Troubleshooting

If Parker misses the beginning of a question, release your voice key, face him, and try again after the voice indicator appears. Unusual key bindings rely on the game's voice signal alone and may take a moment to activate. A voice chat session that started before you approached Parker won't be picked up mid-sentence.

If the app reports that English dictation is unavailable, use ordinary chat or try one of the short Parker phrases with **F8**. An English desktop recognizer is required for voice orders.

If the label stays on **Waiting for Garry's Mod**, switch back to the game, load a map and check that local push-to-talk is enabled. Check Windows desktop microphone permission, the default recording device and the English speech language if recognition fails. The Windows app needs to be running while you play. It does not start with Windows. For an unusual or ambiguous name, aim at the person instead. The direct-order box also accepts short typed commands without the app.

## Privacy and source

The companion uses the local Windows speech engine with GMod focused and local push-to-talk enabled. Near Parker, a fresh signal from the game lets it recognize your voice key. It can start listening on key-down and requires confirmation that GMod voice chat became active before passing on a question. Moving out of range, losing focus or changing sessions cancels dictation.

The companion saves no audio files, has no network connection and never types into chat. It passes recognized orders and addressed questions to the addon for server validation. Unaddressed speech is discarded by the companion. GMod still handles voice chat normally.

While enabled, the addon exchanges a session token, limited readable player names and NPC callsigns, voice-chat bind and activity, status and the latest accepted phrase in garrysmod/data/rda_voice. The session files normally clear on disabling the option or leaving the game. Close the app to stop using it.

The release ZIP’s source folder includes the C# code and a PowerShell build script. Its self-test uses synthesized English speech in memory to check the 20 fixed phrases and, when supported, a dictated question. It checks the Parker prefix and byte limit without opening a microphone.

## Building on Windows

Run `.\build.ps1` from PowerShell on a Windows machine with the .NET Framework 4 compiler and an English desktop speech recognizer. The build writes the executable and synthetic test results to `bin`. Run the app with your regular user account.
