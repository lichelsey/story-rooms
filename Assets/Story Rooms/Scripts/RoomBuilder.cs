using System;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace StoryRooms
{
    /// <summary>
    /// Turns a Story into rooms. The rooms stand in a line. The player walks forward (+Z)
    /// through a doorway on the right: opening room, story rooms, ending room.
    /// </summary>
    public class RoomBuilder
    {
        public const string RootName = "Rooms (built from the story)";

        const float Width = 6, Depth = 6, Height = 3.2f, Wall = 0.1f;
        const float DoorX = 2.2f, DoorWidth = 1.2f, DoorHeight = 2.3f;
        const float ClueX = -0.7f;   // the middle of the wall left of the door
        const float BlockSize = 0.4f;
        const float TableHeight = 0.8f;

        static readonly Color Ink = new Color(0.03f, 0.03f, 0.05f);
        static readonly Color Paper = new Color(0.98f, 0.96f, 0.90f);
        static readonly Color Floor = new Color(0.50f, 0.42f, 0.36f);
        static readonly Color Block = new Color(0.36f, 0.45f, 0.62f);
        static readonly Color Neutral = new Color(0.80f, 0.82f, 0.86f);

        readonly StoryPlayer player;
        readonly Story story;
        Transform root;

        public RoomBuilder(StoryPlayer player)
        {
            this.player = player;
            story = player.story;
        }

        public Transform Build(out TextMeshPro ending)
        {
            root = new GameObject(RootName).transform;
            root.SetParent(player.transform, false);

            var opening = Shell("Opening", 0, Neutral, hasDoor: true, isFirst: true);
            Text(opening, story.title, new Vector3(ClueX, 2.45f, FrontWall), new Vector2(4, 0.8f), 5, player.titleFont);
            Text(opening, story.intro, new Vector3(ClueX, 1.55f, FrontWall), new Vector2(3.6f, 1.2f), 1.8f, player.textFont);
            if (!string.IsNullOrWhiteSpace(story.author))
                Text(opening, story.author, new Vector3(ClueX, 0.7f, FrontWall), new Vector2(3.6f, 0.3f), 1.2f, player.textFont);

            for (int i = 0; i < story.rooms.Count; i++) StoryRoom(story.rooms[i], i + 1);

            ending = Ending(story.rooms.Count + 1);
            return root;
        }

        static float FrontWall => Depth / 2 - Wall / 2 - 0.01f;

        // ---- Rooms ----

        void StoryRoom(Story.Room room, int number)
        {
            var parent = Shell(room.name, number, room.wallColor, hasDoor: true, isFirst: false);
            Text(parent, room.name, new Vector3(ClueX, 2.9f, FrontWall), new Vector2(4, 0.4f), 2.6f, player.titleFont).color = InkOn(room.wallColor);
            Text(parent, room.guide, new Vector3(ClueX, 2.55f, FrontWall), new Vector2(4, 0.4f), 1.7f, player.textFont).color = InkOn(room.wallColor);

            if (room.wallPicture != null)
            {
                float width = Mathf.Min(2.4f, 1.8f * room.wallPicture.width / room.wallPicture.height);
                var frame = Picture(parent, room.wallPicture, width);
                frame.name = "Wall picture";
                frame.localPosition = new Vector3(-Width / 2 + Wall / 2 + 0.01f, 1.6f, 0);
                frame.localRotation = Quaternion.Euler(0, -90, 0);
            }

            foreach (var prop in room.props) AddProp(parent, prop);
            AddClue(parent, room);
        }

        TextMeshPro Ending(int number)
        {
            var parent = Shell("Ending", number, Neutral, hasDoor: false, isFirst: false);
            Text(parent, story.question, new Vector3(0, 2.55f, FrontWall), new Vector2(5, 0.8f), 2.6f, player.titleFont);
            var answer = Text(parent, "", new Vector3(0, 0.9f, FrontWall), new Vector2(5, 0.7f), 1.7f, player.textFont);

            int count = story.rooms.Count;
            float step = Mathf.Min(1.6f, 5.4f / Mathf.Max(1, count));
            for (int i = 0; i < count; i++)
            {
                int choice = i;
                var place = new Vector3((i - (count - 1) / 2f) * step, 1.6f, FrontWall - 0.05f);
                Button(parent, story.rooms[i].name, place, step - 0.15f, () => player.Choose(choice));
            }
            Button(parent, "Play again", new Vector3(2.3f, 0.28f, FrontWall - 0.05f), 1.1f, player.PlayAgain);
            return answer;
        }

        /// <summary>Floor, side walls and front wall. No ceiling, so the rooms stay bright.</summary>
        Transform Shell(string name, int number, Color color, bool hasDoor, bool isFirst)
        {
            var room = new GameObject($"{number}. {name}").transform;
            room.SetParent(root, false);
            room.localPosition = new Vector3(0, 0, number * Depth);

            Box(room, "Floor", new Vector3(0, -Wall / 2, 0), new Vector3(Width, Wall, Depth), Floor);
            Box(room, "Left wall", new Vector3(-Width / 2, Height / 2, 0), new Vector3(Wall, Height, Depth), color);
            Box(room, "Right wall", new Vector3(Width / 2, Height / 2, 0), new Vector3(Wall, Height, Depth), color);
            if (isFirst) Box(room, "Back wall", new Vector3(0, Height / 2, -Depth / 2), new Vector3(Width, Height, Wall), color);

            float z = Depth / 2;
            if (!hasDoor)
            {
                Box(room, "Front wall", new Vector3(0, Height / 2, z), new Vector3(Width, Height, Wall), color);
                return room;
            }
            float doorLeft = DoorX - DoorWidth / 2, doorRight = DoorX + DoorWidth / 2;
            float leftWidth = doorLeft + Width / 2, rightWidth = Width / 2 - doorRight;
            Box(room, "Front wall, left", new Vector3(-Width / 2 + leftWidth / 2, Height / 2, z), new Vector3(leftWidth, Height, Wall), color);
            Box(room, "Front wall, right", new Vector3(doorRight + rightWidth / 2, Height / 2, z), new Vector3(rightWidth, Height, Wall), color);
            Box(room, "Above door", new Vector3(DoorX, (DoorHeight + Height) / 2, z), new Vector3(DoorWidth, Height - DoorHeight, Wall), color);
            return room;
        }

        // ---- Clues ----

        void AddClue(Transform room, Story.Room data)
        {
            float width = data.clueWidth;
            float height = data.cluePicture != null ? width * data.cluePicture.height / data.cluePicture.width : width * 0.75f;
            const float maxHeight = 1.9f; // stay below the room name
            if (height > maxHeight) { width *= maxHeight / height; height = maxHeight; }

            var clue = data.cluePicture != null ? Picture(room, data.cluePicture, width) : Note(room, data.clueText, width, height);
            clue.name = "Clue";

            if (data.cluePlace == CluePlace.OnTable)
            {
                Box(room, "Table", new Vector3(ClueX, TableHeight / 2, 1.2f), new Vector3(1.8f, TableHeight, 0.9f), Floor * 0.8f);
                clue.localPosition = new Vector3(ClueX, TableHeight + 0.03f, 1.2f);
                clue.localRotation = Quaternion.Euler(90, 0, 0);
                var box = clue.gameObject.AddComponent<BoxCollider>();
                box.size = new Vector3(width, height, 0.03f);
                Grabbable(clue.gameObject, 0.2f, readable: true);
                return;
            }

            float middle = Mathf.Max(1.35f, height / 2 + 0.3f);
            clue.localPosition = new Vector3(ClueX, middle, FrontWall);
            if (data.cluePlace == CluePlace.BehindBlocks) StackBlocks(room, width, middle + height / 2);
        }

        void StackBlocks(Transform room, float clueWidth, float clueTop)
        {
            int columns = Mathf.CeilToInt((clueWidth + 0.1f) / BlockSize);
            int rows = Mathf.CeilToInt(clueTop / BlockSize);
            for (int row = 0; row < rows; row++)
            for (int column = 0; column < columns; column++)
            {
                var place = new Vector3(
                    ClueX + (column - (columns - 1) / 2f) * BlockSize,
                    (row + 0.5f) * BlockSize,
                    FrontWall - 0.35f);
                var shade = Color.Lerp(Block, Color.white, ((row + column) % 3) * 0.12f);
                var block = Box(room, "Block", place, Vector3.one * (BlockSize - 0.004f), shade);
                Grabbable(block, 1, readable: false);
            }
        }

        static void Grabbable(GameObject thing, float mass, bool readable)
        {
            var body = thing.AddComponent<Rigidbody>();
            body.mass = mass;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            thing.AddComponent<Grabbable>().readable = readable;
            if (Application.isPlaying && StoryPlayer.InHeadset) thing.AddComponent<XRGrabInteractable>().useDynamicAttach = true;
        }

        // ---- Parts ----

        /// <summary>White words on a dark wall, dark words on a light wall.</summary>
        static Color InkOn(Color wall) => wall.grayscale < 0.5f ? Color.white : Ink;

        GameObject Box(Transform parent, string name, Vector3 position, Vector3 size, Color color)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = position;
            box.transform.localScale = size;
            color.a = 1;
            box.GetComponent<Renderer>().sharedMaterial = new Material(player.solid) { color = color };
            return box;
        }

        Transform Picture(Transform parent, Texture2D image, float width)
        {
            var holder = new GameObject("Picture").transform;
            holder.SetParent(parent, false);
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            UnityEngine.Object.DestroyImmediate(quad.GetComponent<Collider>());
            quad.name = "Image";
            quad.transform.SetParent(holder, false);
            quad.transform.localScale = new Vector3(width, width * image.height / image.width, 1);
            quad.transform.localPosition = new Vector3(0, 0, -0.016f);
            quad.GetComponent<Renderer>().sharedMaterial = new Material(player.picture) { mainTexture = image };
            return holder;
        }

        /// <summary>A sheet of paper with words. Used when a clue has no picture.</summary>
        Transform Note(Transform parent, string words, float width, float height)
        {
            var holder = new GameObject("Note").transform;
            holder.SetParent(parent, false);
            var paper = Box(holder, "Paper", Vector3.zero, new Vector3(width, height, 0.02f), Paper);
            UnityEngine.Object.DestroyImmediate(paper.GetComponent<Collider>());
            Text(holder, words, new Vector3(0, 0, -0.016f), new Vector2(width * 0.88f, height * 0.88f), 3, player.textFont);
            return holder;
        }

        TextMeshPro Text(Transform parent, string words, Vector3 position, Vector2 size, float maxSize, TMP_FontAsset font)
        {
            var text = new GameObject("Text").AddComponent<TextMeshPro>();
            text.transform.SetParent(parent, false);
            text.transform.localPosition = position;
            text.rectTransform.sizeDelta = size;
            text.font = font;
            text.color = Ink;
            text.alignment = TextAlignmentOptions.Center;
            text.enableAutoSizing = true; // long text shrinks, so it never leaves its place
            text.fontSizeMin = 0.4f;
            text.fontSizeMax = maxSize;
            text.text = words;
            return text;
        }

        void Button(Transform parent, string label, Vector3 position, float width, Action onPress)
        {
            var box = Box(parent, "Button: " + label, position, new Vector3(width, 0.45f, 0.08f), Block);
            box.AddComponent<StoryButton>().onPress = onPress;
            if (Application.isPlaying && StoryPlayer.InHeadset)
                box.AddComponent<XRSimpleInteractable>().selectEntered.AddListener(_ => onPress());
            var text = Text(parent, label, position + Vector3.back * 0.05f, new Vector2(width - 0.1f, 0.35f), 1.8f, player.titleFont);
            text.color = Color.white;
        }

        void AddProp(Transform room, Story.Prop prop)
        {
            if (prop.prefab == null) return;
            var copy = UnityEngine.Object.Instantiate(prop.prefab, room);
            copy.name = prop.prefab.name;
            copy.transform.localPosition = prop.position;
            copy.transform.localRotation = Quaternion.Euler(0, prop.turn, 0);
            copy.transform.localScale = prop.prefab.transform.localScale * prop.scale;
            if (copy.GetComponentInChildren<Collider>() != null) return;
            foreach (var mesh in copy.GetComponentsInChildren<MeshFilter>())
            {
                if (mesh.sharedMesh == null) continue;
                var box = mesh.gameObject.AddComponent<BoxCollider>();
                box.center = mesh.sharedMesh.bounds.center;
                box.size = mesh.sharedMesh.bounds.size;
            }
        }
    }
}
