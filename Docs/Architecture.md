# Architecture

Why the game is built the way it is.

## The host owns the game

One machine runs every rule, and the others send requests and mirror the result. Peers simulating in lockstep would need a deterministic simulation across machines, which floating point movement, random chance and an AI that answers when it likes all work against. The cost is that the game ends for everyone when the host leaves, and that joined players feel latency in everything except their own walking, which they predict.

## Own protocol over ENet

The transport is Godot's `ENetMultiplayerPeer` used as a packet pipe, not Godot's high-level multiplayer. Remote procedures and synchronizer nodes would tie the rules to the scene tree; with plain messages the simulation stays ordinary C# objects that run and test without it. The price is writing the synchronization by hand.

## One state object for saving and sending

`GameState` is plain data that serializes to JSON. The same text is the save file and what a joining player receives, and later updates send parts of it. A binary or per-field delta format would be smaller, but a settlement of at most 8 players on mostly small maps does not need it, and one format means a field cannot be saved yet forgotten on the wire.

## Characters belong to a machine

There are no accounts, and a name alone would let anyone who types it take another's character, pack and friendships. Each installation therefore makes a secret on first run, and a character answers only to the secret it was made with, which finds it in each campaign without a name being typed. It is not authentication: the connection is unencrypted, so it guards against mistakes and casual impersonation among friends.

## Rules apart from nodes

The simulation holds no nodes. Views read the state and draw it, and report input as commands. Host and joined player therefore share every screen, and nothing on screen can be the only record of something.

## The AI is a director with tools, not the game

The AI never edits state. It calls tools that enforce the limits, on the game's thread, so whatever it answers, it changes the game only within those limits. Talk replies are typed and clipped, and only a few answers a day can move each friendship, so chatting cannot be farmed.

## The game is whole without the AI

An AI tool may be absent, signed out, slow or out of quota. Villagers have authored routines and lines, and arrivals, festivals and progression depend only on rules. The authored storyteller runs every day whether or not the AI is on, so a day never waits on the AI, and it also answers when a talk times out.

## Only the host runs the AI

Directing the same world from several machines would conflict, and joined players would each need their own tools and accounts. The conversations therefore live with the host's saves, and play counts against the host's account.

## Older saves

A save carries no version. `IWorldUpgrade` is the place where loading adds whatever a newly made world has and the save lacks, so a settlement could keep going as content is added. Until release it adds nothing: a world is not carried across a change to the shape of its maps (such as the division into areas), and `HostSession.Version` keeps mismatched machines apart.

## Generated art and sound

The art comes from `Scripts/MakeArt.cs` and the sound effects and music are synthesized while playing. The repository then holds no third-party assets to license, and the art is changed as code.

## Flat, human-readable content

Items, crops, recipes, villagers and the rest are C# tables in one class instead of Godot resources, so they are type checked, searchable and usable in tests without loading assets.
