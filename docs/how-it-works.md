# How it works

A story is a data file. When you press Play, the kit reads it and builds the rooms in a line. The player walks from the opening room to the ending room.

## The files (in `Assets/Story Rooms`)

| File | What it does |
|---|---|
| `Scripts/Story.cs` | The form: every field, and the checks that show warnings |
| `Scripts/RoomBuilder.cs` | Builds walls, doors, clues, blocks, props and buttons |
| `Scripts/StoryPlayer.cs` | Starts the story, picks headset or desktop, checks the answer |
| `Scripts/DesktopPlayer.cs` | Mouse and keyboard: walk, look, pick up, throw |
| `Editor/StoryEditor.cs` | The Story Rooms menu, Play and Preview |

`Grabbable.cs` and `StoryButton.cs` are small markers for things the player can use.

## Where things go

- `Assets/Stories`: stories and their pictures
- `Assets/Story Rooms/Props`: models you can put in a room
- `Assets/Story Rooms/Play.unity`: the one scene. It holds a light and the Story Player.

## Add a clue place

1. In `Story.cs`, add a name to `CluePlace`.
2. In `RoomBuilder.cs`, handle it in `AddClue`. `OnTable` is a short example.
3. Play the example with your new place.

## Add a prop

Put a prefab in the Props folder. Its zero point should be on the floor and its size in metres. The kit adds a collider if the prefab has none.

## Headset play

With a headset, the kit uses the XR Origin from the Unity Starter Assets, and each grabbable object gets an `XRGrabInteractable`. On a Mac, Unity starts a pretend headset for tests. The kit switches it off.
