using System;
using System.Collections.Generic;
using UnityEngine;

namespace StoryRooms
{
    /// <summary>How the player reaches a clue.</summary>
    public enum CluePlace
    {
        BehindBlocks, // on the wall, covered by blocks the player takes away
        OnTable,      // a loose note the player picks up and reads
        OnWall        // in plain sight
    }

    /// <summary>One story. Fill it in from the Inspector. No code needed.</summary>
    [CreateAssetMenu(menuName = "Story Rooms/Story", fileName = "My Story")]
    public class Story : ScriptableObject
    {
        [Header("Opening")]
        public string title = "My story";
        [TextArea(3, 6)] public string intro = "Tell the player what they want to find out.";
        public string author = "";
        public AudioClip music;

        [Header("Rooms, in the order the player walks through them")]
        public List<Room> rooms = new List<Room>();

        [Header("Ending")]
        [TextArea(2, 4)] public string question = "Which room does not fit?";
        [Tooltip("The number of the room that is the answer. 1 is the first room.")]
        [Min(1)] public int answerRoom = 1;
        [TextArea(2, 5)] public string rightText = "Yes. Explain why.";
        [TextArea(2, 5)] public string wrongText = "Not this one. Look again.";

        [Serializable]
        public class Room
        {
            public string name = "Room";
            [TextArea(2, 3)] public string guide = "";
            public Color wallColor = new Color(0.86f, 0.84f, 0.80f);

            [Header("Clue: a picture, or words if you have no picture")]
            public Texture2D cluePicture;
            [TextArea(2, 6)] public string clueText = "";
            public CluePlace cluePlace = CluePlace.BehindBlocks;
            [Tooltip("Width in metres. Make it large to make the clue feel important.")]
            [Range(0.3f, 2.4f)] public float clueWidth = 1.1f;

            [Header("Decoration")]
            [Tooltip("Optional. Hangs on the left wall.")]
            public Texture2D wallPicture;
            public List<Prop> props = new List<Prop>();
        }

        [Serializable]
        public class Prop
        {
            public GameObject prefab;
            [Tooltip("Metres from the middle of the floor. X is right, Y is up, Z is forward.")]
            public Vector3 position;
            [Range(0, 360)] public float turn;
            [Min(0.01f)] public float scale = 1;
        }

        /// <summary>Plain-language problems. The Inspector shows them.</summary>
        public List<string> Problems()
        {
            var found = new List<string>();
            if (rooms.Count == 0) found.Add("Add at least one room.");
            if (rooms.Count > 6) found.Add("Use six rooms or fewer, so all the answer buttons fit on the wall.");
            if (rooms.Count > 0 && answerRoom > rooms.Count)
                found.Add($"Answer Room is {answerRoom}, but the story has {rooms.Count} rooms.");
            if (Words(intro) > 45) found.Add($"The intro has {Words(intro)} words. Keep it under 45, so it fits the wall.");
            for (int i = 0; i < rooms.Count; i++)
            {
                var r = rooms[i];
                string label = $"Room {i + 1} ({r.name})";
                if (r.cluePicture == null && string.IsNullOrWhiteSpace(r.clueText)) found.Add($"{label} has no clue.");
                if (r.cluePicture == null && Words(r.clueText) > 40) found.Add($"{label}: the clue has {Words(r.clueText)} words. Keep it under 40.");
                if (Words(r.guide) > 20) found.Add($"{label}: the guide has {Words(r.guide)} words. Keep it under 20.");
                if (r.props.Exists(p => p.prefab == null)) found.Add($"{label} has a prop with no prefab.");
            }
            return found;
        }

        static int Words(string text) =>
            string.IsNullOrWhiteSpace(text) ? 0 : text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Length;
    }
}
