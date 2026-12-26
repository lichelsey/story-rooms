using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace StoryRooms.EditorTools
{
    /// <summary>The Story Rooms menu, and the checks and buttons in the Story Inspector.</summary>
    [CustomEditor(typeof(Story))]
    public class StoryEditor : Editor
    {
        const string ScenePath = "Assets/Story Rooms/Play.unity";
        const string StoriesFolder = "Assets/Stories";
        const string ExamplePath = StoriesFolder + "/Which is fake/Which is fake.asset";

        public override void OnInspectorGUI()
        {
            var story = (Story)target;
            var problems = story.Problems();
            if (problems.Count == 0) EditorGUILayout.HelpBox("This story is ready to play.", MessageType.Info);
            foreach (var problem in problems) EditorGUILayout.HelpBox(problem, MessageType.Warning);

            using (new EditorGUI.DisabledScope(Application.isPlaying))
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Play this story", GUILayout.Height(28))) { Use(story); EditorApplication.EnterPlaymode(); }
                if (GUILayout.Button("Preview the rooms", GUILayout.Height(28))) Preview(story);
            }
            EditorGUILayout.Space();
            DrawDefaultInspector();
        }

        [MenuItem("Story Rooms/New story", priority = 0)]
        public static void NewStory()
        {
            var story = CreateInstance<Story>();
            story.title = "My story";
            story.intro = "Someone left three notes. One of them is a lie. Walk through the rooms and find it.";
            story.question = "Which note is the lie?";
            story.answerRoom = 2;
            story.rightText = "Yes. The shop was closed all day, so nobody bought bread there.";
            story.wrongText = "Not this one. Compare the notes again.";
            story.rooms.Add(new Story.Room { name = "Kitchen", guide = "Take the blocks away.", clueText = "Monday.\nThere is no bread in the house.", wallColor = new Color(0.93f, 0.86f, 0.70f) });
            story.rooms.Add(new Story.Room { name = "Hall", guide = "Pick up the note.", clueText = "Monday.\nI bought bread at the shop.", cluePlace = CluePlace.OnTable, clueWidth = 0.6f, wallColor = new Color(0.74f, 0.83f, 0.78f) });
            story.rooms.Add(new Story.Room { name = "Shop", guide = "Read the sign.", clueText = "CLOSED\non Mondays", cluePlace = CluePlace.OnWall, wallColor = new Color(0.80f, 0.76f, 0.86f) });

            Directory.CreateDirectory(StoriesFolder);
            AssetDatabase.CreateAsset(story, AssetDatabase.GenerateUniqueAssetPath(StoriesFolder + "/My Story.asset"));
            AssetDatabase.SaveAssets();
            Use(story);
            Selection.activeObject = story;
            EditorGUIUtility.PingObject(story);
        }

        [MenuItem("Story Rooms/Open the example", priority = 1)]
        public static void OpenExample()
        {
            var story = AssetDatabase.LoadAssetAtPath<Story>(ExamplePath);
            Use(story);
            Selection.activeObject = story;
        }

        /// <summary>Opens the Play scene and puts this story in it.</summary>
        public static StoryPlayer Use(Story story)
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
            {
                if (!Application.isBatchMode) EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
                EditorSceneManager.OpenScene(ScenePath);
            }
            var player = FindObjectOfType<StoryPlayer>();
            player.ClearRooms();
            if (player.story != story)
            {
                player.story = story;
                EditorUtility.SetDirty(player);
            }
            EditorSceneManager.SaveScene(player.gameObject.scene);
            return player;
        }

        /// <summary>Shows the rooms in the Scene view. They are not saved with the scene.</summary>
        public static void Preview(Story story)
        {
            var rooms = Use(story).Build();
            foreach (var part in rooms.GetComponentsInChildren<Transform>(true)) part.gameObject.hideFlags = HideFlags.DontSave;
            Selection.activeObject = story;
            if (SceneView.lastActiveSceneView != null)
                SceneView.lastActiveSceneView.LookAt(new Vector3(0, 1, (story.rooms.Count + 1) * 3f), Quaternion.Euler(50, -35, 0), 14);
        }
    }
}
