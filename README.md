# Story Rooms | Unity, C#, XR Interaction Toolkit

Story Rooms is a free, open-source Unity template for making walk-through mystery and escape-room-style stories without code. Fill in one form with your rooms, clues and answer. The template builds the rooms and runs the story. Play with a mouse and keyboard, or in a VR headset.

![Story Rooms: build a mystery that people walk through](docs/images/cover.png)

![Fill in one form and get a story to walk through](docs/images/how-it-works.png)

## Quick Start

**Requirements:** [Unity Hub](https://docs.unity.com/en-us/hub/install-hub) and Unity **2021.3.34f1** ([Unity archive](https://unity.com/releases/editor/archive))

```bash
git clone https://github.com/lichelsey/story-rooms.git
```

Or choose **Code > Download ZIP** on this page.

1. In Unity Hub, choose **Add project from disk** and pick the `story-rooms` folder. The first start takes several minutes.
2. In the top menu, choose **Story Rooms > New story**. This creates a small story that already works.
3. Select **Play this story**, then click in the Game view.
4. Stop playing, change the form, and play again.

To see a finished story, choose **Story Rooms > Open the example**.

![The included example, Which is fake?](docs/images/example-story.png)

## Use It with Your AI

Copy this into your AI assistant. Teachers can add a lesson, and writers can add a short story, in the last line.

```
Help me make a walk-through mystery with https://github.com/lichelsey/story-rooms

1. Read README.md, docs/write-a-good-room.md and Assets/Story Rooms/Scripts/Story.cs.
2. If I added material below, turn it into rooms and clues. For a lesson, make one source unreliable. If I added nothing, ask me what my story is about, one question at a time. Then suggest the rooms, the clues and the answer. Wait for my OK.
3. If you can edit files on my computer, download the project and add my story in Assets/Stories. Copy the format of "Which is fake.asset". If you cannot, give me the text to paste into each field of the story form.
4. Tell me the steps I must do myself in Unity, one at a time.

My material (optional): [paste your lesson or story here]
```

## Features

### Story Editor
- One form for the whole story, with no code
- Warnings for missing clues, long texts and a wrong answer number
- **Preview the rooms** without playing

### Rooms and Clues
- One to six rooms, built automatically with walls, doors and labels
- Clues as pictures or plain text
- Three clue places: behind blocks, on a table, on a wall
- Adjustable clue size, wall color, wall picture and music
- Five included props: bed, laptop, phone, cup, bottle

![Three ways to hide a clue: behind blocks, on a table, on a wall](docs/images/clue-places.png)

### Gameplay
- Pick up, read and throw objects with physics
- Ending room with one answer button per room
- Separate text for right and wrong answers

![How it plays: uncover, read, decide](docs/images/how-it-plays.png)

### Platforms
- Desktop play with mouse and keyboard
- Headset play through OpenXR (not tested yet)

## Technical Stack

- **Engine:** Unity 2021.3.34f1 (LTS)
- **Language:** C#
- **Rendering:** Universal Render Pipeline 12.1
- **VR:** XR Interaction Toolkit 2.5.1, OpenXR 1.9.1
- **Input:** Unity Input System
- **Text:** TextMesh Pro
- **Story data:** ScriptableObject

## Usage

### Story Form

<img src="docs/images/story-form.png" alt="The story form in Unity" width="380">

| Field | Description |
|---|---|
| `Title`, `Intro`, `Author`, `Music` | Opening room |
| `Rooms` | The rooms, in walking order |
| `Clue Picture` | An image. Leave it empty to use `Clue Text`. |
| `Clue Text` | Words on a sheet of paper |
| `Clue Place` | `Behind Blocks`, `On Table` or `On Wall` |
| `Clue Width` | 0.3 to 2.4 metres |
| `Wall Picture`, `Props` | Decoration |
| `Question` | The question in the ending room |
| `Answer Room` | The number of the right room. 1 is the first room. |
| `Right Text`, `Wrong Text` | What the player reads after an answer |

### Controls

| Input | Action |
|---|---|
| W A S D or arrows | Walk |
| Mouse | Look |
| Left click | Pick up, put down, press a button |
| Right click | Throw |
| Esc | Free the mouse |

### Build

- **Mac or Windows:** File > Build Settings > Build
- **Meta Quest:** add Android Build Support in Unity Hub, switch the platform to Android, then Build and Run

## Use Cases

- **Teaching:** compare three sources and find the unreliable one
- **Language learning:** find the note that does not match the pictures
- **Interactive fiction:** turn a short mystery into a place
- **Exhibitions:** a small walk-through piece on a laptop
- **Prototyping:** test a room-scale story idea before you build it in full

## Project Structure

```
story-rooms/
├── Assets/
│   ├── Stories/                  # your stories and their pictures
│   │   └── Which is fake/        # finished example
│   └── Story Rooms/
│       ├── Play.unity            # the one scene
│       ├── Scripts/
│       │   ├── Story.cs          # story data and checks
│       │   ├── RoomBuilder.cs    # builds rooms, clues and buttons
│       │   ├── StoryPlayer.cs    # starts the story, checks the answer
│       │   ├── DesktopPlayer.cs  # mouse and keyboard
│       │   ├── Grabbable.cs
│       │   └── StoryButton.cs
│       ├── Editor/
│       │   └── StoryEditor.cs    # menu, form and preview
│       ├── Props/
│       └── Fonts/
├── docs/
├── Packages/
└── ProjectSettings/
```

## Documentation

- [Write a good room](docs/write-a-good-room.md): how to plan clues
- [How it works](docs/how-it-works.md): the code, and how to add a clue place or a prop
- [Contributing](CONTRIBUTING.md)

## FAQ

### How do I make a VR story without coding?

Open Story Rooms in Unity, choose **Story Rooms > New story**, and fill in the form: a title, one to six rooms, a clue for each room and the answer. The template builds the rooms. Headset play is included but not tested yet, so start with desktop play.

### Can I use it without a headset?

Yes. Without a headset, Story Rooms plays on a computer with a mouse and keyboard.

### Is it free for teachers and classes?

Yes. Story Rooms is free, and the code has an MIT license, so you can use, change and share it in class. You also need Unity, which has a free plan for personal use. Check [Unity's plans](https://unity.com/products) for your school.

### Can AI write the story for me?

Yes. Copy the block in [Use It with Your AI](#use-it-with-your-ai). The AI can suggest the rooms, clues and answer. You still open Unity, check the story and play it yourself.

## Troubleshooting

| Problem | Fix |
|---|---|
| The mouse does nothing | Click in the Game view. |
| Unity asks to change the version | Install 2021.3.34f1. Other versions are not tested. |
| The rooms did not change | Stop playing, change the form, then select **Play this story**. |
| A picture does not appear | Drag it into `Assets/Stories` first, then into `Clue Picture`. |

## Status

Tested in Unity 2021.3.34f1 on macOS: the new-story template and the example, from start to end, with scripted desktop play. Windows and headset play are not tested yet. Test reports are welcome in [Issues](https://github.com/lichelsey/story-rooms/issues).

## Citation

If you use Story Rooms in a class, a project or a paper, please cite it. GitHub shows the reference under **Cite this repository**.

## License

Code: [MIT](LICENSE). Example story: CC BY 4.0. Included Unity and font files keep their own licenses. See [THIRD-PARTY.md](THIRD-PARTY.md).

Created by Chelsey Li, from her 2024 VR project "Which is fake?".
