using UnityEngine;

namespace StoryRooms
{
    /// <summary>Marks an object that the player can pick up.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public class Grabbable : MonoBehaviour
    {
        [Tooltip("Turn to face the player while held, so they can read it.")]
        public bool readable;
    }
}
