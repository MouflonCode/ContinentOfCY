# Chat And Social

## Intent

Keep speech scoped the way Mu and most modern MMOs do: nearby talk by default, private and group channels for a chosen audience, and a whole-Game Server post when the player means everyone on that world.

Each Game Server owns its own chat. Players on different Game Servers do not share these channels.

## Channels

Shared `ChatChannel` is the extendable list. Live channels and reserved later channels use the same packet, parser, and tab bar.

### Live

- **Say** is the default. Plain text reaches players inside the speaker's Area of Interest leave radius: 26 in town, 46 in the field. Nearby hearing uses distance, not the town visibility cap, so a packed town still lets close players talk.
- **Whisper** is a private message to one character name on the same Game Server. Type `/w Name message`, `/whisper Name message`, or `/pm Name message`. The sender and the named character both see the line. A missing name gets a System note.
- **Post** is the whole-Game Server broadcast. Type `/post message`. Every session on that Game Server sees it.
- **System** is server and client notes: welcome, experience, command errors, and later-channel replies. Combat notes stay on the System filter.

### Later

These channels are reserved on `ChatChannel` and in Shared `ChatParser`. They stay unimplemented until the matching feature exists:

- **Party** (`~message`) waits for parties.
- **Guild** (`@message`) waits for guilds.
- **Alliance** (`@@message`) waits for guild alliances.
- **Friends** stay a list and presence feature. Whispers already cover private messages to a name. A friend list, online status, and friend-only tools land with friends.
- Zone or map chat, trade chat, and cross-server chat stay out until those systems exist.

A party, guild, or alliance prefix currently returns a System note that the channel will arrive with that feature.

## HUD

The chat window uses its own UI Toolkit document, the same way the HUD does. Layout lives in `GameChat.uxml` and `GameChat.uss`, so chat style can change without editing `GameHud`. The window uses the dark-fantasy HUD art and follows the Mu chat layout: a history well, channel filters, and a compose row.

- The window uses `chat_frame`, gold `CHAT` title, and sits on the left above the health orb.
- Drag the window from the title bar or the bronze frame. The log, Say, Whisper, Post, and System tabs, text field, and Send button stay clickable. A press or drag on the chat window is HUD input, even when the chat field is idle. It does not start a move or attack, and it does not cancel the walk, chase, or attack already in progress.
- The log is a scrollable well. The well stays transparent so the dark-fantasy `chat_frame` shows through. New lines stick to the bottom. The player can scroll back through earlier lines. The log keeps the latest 200 lines. The vertical scrollbar is a thin gold thumb on a faint track, with no arrow buttons. The log shrinks inside the window so the scrollbar stays in the well and does not cover the Say, Whisper, Post, and System filters.
- Chat lines follow a Guild Wars-like two-tone: a bold heading in the channel color, then the message in a lighter body color.
- Say is nearby local talk. The sender name is green (`#93ee95`) and the message is white (`#ffffff`).
- Whisper headings are purple (`#f170ee`) and whisper text is light purple (`#e4a7e3`). Incoming lines use `Name whispers:`. Outgoing lines use `To Name:`.
- Party chat is reserved. When it arrives, headings will be blue (`#4ac3e8`) and party text light cyan (`#d5f8fc`).
- System notes, including the welcome line, experience gains, and command errors, use a pale red `System:` heading (`#ff7f6a`) and beige text (`#e8ded9`). Combat notes use the same palette with a `Combat:` heading.
- Post lines keep a gold `[Post]` tag so a Game Server shout stays distinct from nearby Say. Guild chat, when it arrives, will use a reserved teal heading.
- Say, Whisper, Post, and System tabs filter the log. All start on. Turning a tab off hides that channel until it is turned on again. Party and guild tabs join this bar when those channels exist.
- Enter starts editing in the chat text area when it is idle, so the caret appears and typing goes into chat the same way a click in the text area does. The opening Enter stays held until release, so that press does not send or leave chat. A later Enter sends the typed message if it is not empty, then leaves chat mode. Send also posts the line. Empty text does not send. Escape leaves the field.
- The window stays on screen. While the chat field is focused, typing stays in chat. Clicks on the chat window do not move or retarget the character, whether or not chat is focused. A walk already in progress continues to its destination. World clicks still move or attack. Inventory, close, skill, name-plate, camera, and presentation hotkeys wait until chat loses focus.

## Slice status

Nearby Say, whisper, post, and System are live on each Game Server. Shared `ChatParser` and `ChatChannel` are the seam for later party, guild, alliance, and friend work. Friends, party chat, guild chat, and alliance chat stay later milestones.
