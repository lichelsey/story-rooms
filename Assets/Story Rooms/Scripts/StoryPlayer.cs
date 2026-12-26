using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;

namespace StoryRooms
{
    /// <summary>Put a Story here and press Play. Builds the rooms and adds the player.</summary>
    public class StoryPlayer : MonoBehaviour
    {
        public Story story;

        [Header("Parts (no need to change)")]
        public GameObject vrPlayer;
        public Material solid;
        public Material picture;
        public TMP_FontAsset titleFont;
        public TMP_FontAsset textFont;

        /// <summary>True when a real headset runs the story.</summary>
        public static bool InHeadset => Loader != null && !IsPretendHeadset;

        static XRManagerSettings Manager =>
            XRGeneralSettings.Instance != null ? XRGeneralSettings.Instance.Manager : null;

        static XRLoader Loader => Manager != null ? Manager.activeLoader : null;

        // Unity on a Mac has no headset support, so it starts a pretend one for tests.
        static bool IsPretendHeadset => OpenXRRuntime.name == "Unity Mock Runtime";

        TextMeshPro ending;

        void Start()
        {
            if (story == null)
            {
                Debug.LogError("Drag a story into the Story field of the Story Player object.", this);
                return;
            }
            if (Loader != null && IsPretendHeadset) Manager.DeinitializeLoader();

            Build();
            var start = new Vector3(0, 0, -1.5f);
            if (InHeadset) Instantiate(vrPlayer, start, Quaternion.identity);
            else DesktopPlayer.Create(start);

            if (story.music != null)
            {
                var source = gameObject.AddComponent<AudioSource>();
                source.clip = story.music;
                source.loop = true;
                source.volume = 0.5f;
                source.Play();
            }
        }

        /// <summary>Builds the rooms in the scene. Also used by the Preview button.</summary>
        public Transform Build()
        {
            ClearRooms();
            var builder = new RoomBuilder(this);
            var rooms = builder.Build(out ending);
            return rooms;
        }

        public void ClearRooms()
        {
            var old = transform.Find(RoomBuilder.RootName);
            if (old == null) return;
            old.name = "Removed";
            if (Application.isPlaying) Destroy(old.gameObject);
            else DestroyImmediate(old.gameObject);
        }

        /// <summary>Called by the answer buttons. The first room is 0.</summary>
        public void Choose(int room)
        {
            ending.text = room == story.answerRoom - 1 ? story.rightText : story.wrongText;
        }

        public void PlayAgain() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
