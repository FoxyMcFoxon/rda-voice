# RDA Server Voice · 0.7.29

Use normal Garry’s Mod voice chat to speak with Dr. Grace Augustine, Colonel Quaritch or Parker Selfridge, give your squad orders or call your AI pilot. This optional server addon connects the RDA addons to the local English speech engine in [Auris v1.4.0](https://github.com/ds-kimi/Auris/releases/tag/v1.4.0). Players receive Lua through GMod as usual. They don't install a Windows app, a model or a native module.

## Upgrading from 0.7.17

The updated gameplay addons provide the new conversations. An existing 0.7.17 server bridge works with them. This server package updates the setup guide and the confirmation message shown after you opt in. If you already have the 0.7.17 bridge running, update the gameplay addons first. To get the new message, replace only **addons/rda_server_voice/lua/autorun/server/rda_local_voice.lua** while the server is stopped. Keep your existing Auris configuration, model, module and channel policy.

## What players do

1. Open **Q → RDA SEC-OPS → Voice & subtitles → Microphone** under RDA Tactical or RDA NextBots. Choose **Enable voice recognition on this server**. The client remembers this choice for the server address. The Windows companion pauses when server recognition is active.
2. Hold your usual **GMod voice key**, pause briefly for the voice indicator, speak one short sentence and release. Let the previous answer finish before giving another order.
3. Start with the name of the person you want to speak to. For example, stand near Grace and say “Grace, tell me about Pandora.” Wait for her answer before asking another question.
4. To withdraw, choose **Stop server recognition** in the same menu. Also untick **Use RDA Voice on this PC** if you previously enabled the desktop app and do not want that fallback.

### Nearby conversations

Stay on foot, in clear sight and within 154 Source units of the person you are addressing. Use a single question and let them finish answering.

| Listener | Try saying |
| --- | --- |
| Dr. Grace Augustine | “Grace, how does the Avatar Program work?” or “Doctor Augustine, tell me about the wildlife.” |
| Colonel Quaritch | “Colonel, what are my orders?” or “Quaritch, what about Parker?” |
| Parker Selfridge | “Parker, how are you?” or “Selfridge, are we making money?” |

Other players nearby may hear the answer. You can also use normal chat. For a private conversation, face the character, press **E**, scroll through the replies and press **E** again to choose one. Press **Reload** to leave. Asking Grace how the link works only starts a conversation. In the lab, select **Use a link bed** to send her into an available bed.

### Squad orders

Near a soldier from your own squad, say “On me”, “Single column on me”, “Check that out” or “Secure the area”. Say “Squad, hold” for a one-word order. Keep aiming at the intended target until the order is acknowledged.

One visible, eligible member of your own on-foot squad must stay within 400 units, with at most 96 units of vertical separation. For one to four soldiers, start with **you**, **you two**, **you three** or **you four**. Point at the first soldier as you press your voice key, then aim at the destination. Everyone you address must be in earshot. Say **full squad, on me** to bring them back. The original listener, speaker, team, life, access and selected squad are checked again before an action. A nearby stranger, a distant squad and another player’s squad cannot receive your local order. Use the existing radio or tactical controls for remote operations. Normal voice audibility to other players is unchanged.

### Aircraft and special orders

For pilot commands, stand within 400 units of one visible, authorized AI cockpit or sit in that aircraft as a passenger. Start with **Pilot**. Try “Pilot, take us up”, “Pilot, fly over there” and “Pilot, land there”. Keep the destination in sight until acknowledged. A human pilot, changing seats, a different aircraft or an unavailable action blocks the order. Server bridges from 0.7.15 and earlier supported players on foot only. Upgrade those versions using the installation steps below.

For a special order, aim at a hostile NPC. An assault soldier, breacher or support gunner in the addressed group needs the Avatar equipment pack and a clear shot. **Gas** is a short nonlethal game effect that slows nearby hostile NextBots or makes standard NPCs cower. **Burn** uses a short burst from the RDA flame rifle. The commands require a specialist within 850 and 460 game units of the target respectively. No AMP weapons are used. You may disable speech with the server controls below.

Players can use the Commands tab in the optional Windows app as a reference. There is no need to run the app to play on a server with voice recognition. English recognition uses a vocabulary of phrases and variations. It can miss words or hear them incorrectly. Use one direct command at a time and check the response.

## Before installing

Use a stopped, backed-up 64-bit dedicated server. Install **RDA NextBots 0.7.29** and its dependencies. Install **RDA Tactical Map 0.7.29** as well for squad commands. Access to these Workshop addons is separate from this public download. The server administrator must be able to install native modules. Check the [upstream requirements and license](https://github.com/ds-kimi/Auris/tree/v1.4.0) before deploying.

Choose a dedicated Auris setup with no logger, subtitles extension, Discord relay, custom transcription subscriber, or cloud backend. The bridge checks for competing consumers and expects a local model. Inform players before enabling the module. Auris temporarily buffers game voice on the server, including voice before the transcription decision. RDA only submits eligible, opted-in speech for local transcription and does not save audio files or log transcripts. Normal speech within earshot can be processed even if it is not an order. Recognition can make mistakes. Use the server policy below to exclude private channels. This addon cannot control recordings made by other software.

## Install on the server

1. Extract **RDA_Server_Voice_v0.7.29.zip** into the server’s **garrysmod** folder. It includes the RDA bridge and a copy of the free Auris base Lua addon configured for one CPU worker. Do not mix it with another Auris installation.
2. Download the matching upstream CPU module for [Windows x64](https://github.com/ds-kimi/Auris/releases/download/v1.4.0/auris-v1.4.0-gm_auris_win64-cpu.zip) or [Linux x64](https://github.com/ds-kimi/Auris/releases/download/v1.4.0/auris-v1.4.0-gm_auris_linux64-cpu.zip). Put the extracted **gmsv_auris_win64.dll** or **gmsv_auris_linux64.dll** in **garrysmod/lua/bin/**. Keep the upstream filename, including .dll on Linux.
3. Download the [English ACFT model from FUTO](https://voiceinput.futo.org/VoiceInput/base_en_acft_q8_0.bin) into **garrysmod/data/auris/base_en_acft_q8_0.bin**. Create missing directories. See **Dependencies.sha256** for the files used in verification.
4. For custom gamemodes, configure the local public voice policy below. Start the server and run **rda_server_voice_status** in the server console. Look for **Local Auris**. If the option doesn't appear in Q, check the module, model, RDA versions and policy. Restart after changing dependencies.
5. Join, opt in and try the examples above. If you have voice chat disabled or are playing offline without an actual voice transmission, use the quick wheel or ordinary chat.

## Public channel policy

Sandbox assumes ordinary proximity speech unless a server hook overrides it. If you run radio or team voice on Sandbox, install the same policy as for a custom gamemode. Custom gamemodes default to disabled. The server hook **RDA_LocalVoicePublic(player)** must return true only while the normal public channel is selected, including idle ticks immediately before and after the utterance. Return false for muted users, restricted voice, or unknown states. Replace the illustrative function with the server’s actual channel check.

    hook.Add("RDA_LocalVoicePublic", "LocalRP", function(ply)
        return MyVoiceSystem.IsLocalPublicChannel(ply) == true
    end)

Only if every in-game voice transmission is public, a custom gamemode can instead use **rda_server_voice_public 1**. Leave it at zero on servers with restricted channels. The existing **RDA_RadioAccess** and squad permissions remain in effect. The app can never grant a permission the server denies.

## Operations

**rda_server_voice 0** switches off RDA server recognition and cancels pending requests. Use **rda_server_voice 1** to enable the bridge again. These commands do not unload the upstream module or stop its native voice buffer. To completely remove the feature, stop the server and remove the two addon folders, the Auris module and model you installed. Keep any unrelated files.

These are free addon files. The Auris base is copyright ds-kimi. The upstream license is included in **addons/auris/LICENSE**. The included config changes CPU scheduling, worker count, queue length and the initial prompt. The model and native modules come directly from their publishers.
