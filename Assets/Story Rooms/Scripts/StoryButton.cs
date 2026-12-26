using System;
using UnityEngine;

namespace StoryRooms
{
    /// <summary>A box the player can press.</summary>
    public class StoryButton : MonoBehaviour
    {
        public Action onPress;
        public void Press() => onPress?.Invoke();
    }
}
