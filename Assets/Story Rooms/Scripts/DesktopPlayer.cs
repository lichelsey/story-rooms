using UnityEngine;
using UnityEngine.InputSystem;

namespace StoryRooms
{
    /// <summary>
    /// Mouse and keyboard player, used when no headset is connected.
    /// WASD or arrows: walk. Mouse: look. Click: pick up, put down, press. Right click: throw. Esc: free the mouse.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class DesktopPlayer : MonoBehaviour
    {
        const float Speed = 2.6f, LookSpeed = 0.12f, Reach = 3f, HoldDistance = 1.1f, ThrowSpeed = 6f;

        CharacterController body;
        Camera eyes;
        float pitch;
        Rigidbody held;

        public Camera Eyes => eyes;
        public Rigidbody Held => held;

        public static DesktopPlayer Create(Vector3 position)
        {
            var thing = new GameObject("Desktop player");
            thing.transform.position = position;
            var controller = thing.AddComponent<CharacterController>();
            controller.height = 1.7f;
            controller.radius = 0.25f;
            controller.center = Vector3.up * 0.87f;

            var player = thing.AddComponent<DesktopPlayer>();
            player.body = controller;
            player.eyes = new GameObject("Eyes").AddComponent<Camera>();
            player.eyes.gameObject.AddComponent<AudioListener>();
            player.eyes.gameObject.tag = "MainCamera";
            player.eyes.transform.SetParent(thing.transform, false);
            player.eyes.transform.localPosition = Vector3.up * 1.6f;
            player.eyes.nearClipPlane = 0.05f;
            player.eyes.fieldOfView = 70;
            player.eyes.clearFlags = CameraClearFlags.SolidColor;
            player.eyes.backgroundColor = new Color(0.74f, 0.82f, 0.90f);
            return player;
        }

        void Update()
        {
            var mouse = Mouse.current;
            var keys = Keyboard.current;
            if (mouse == null || keys == null) return;

            if (keys.escapeKey.wasPressedThisFrame) Cursor.lockState = CursorLockMode.None;
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                if (mouse.leftButton.wasPressedThisFrame) Cursor.lockState = CursorLockMode.Locked;
                return;
            }

            var look = mouse.delta.ReadValue() * LookSpeed;
            pitch = Mathf.Clamp(pitch - look.y, -80, 80);
            transform.Rotate(0, look.x, 0);
            eyes.transform.localRotation = Quaternion.Euler(pitch, 0, 0);

            float x = Axis(keys.dKey.isPressed || keys.rightArrowKey.isPressed, keys.aKey.isPressed || keys.leftArrowKey.isPressed);
            float z = Axis(keys.wKey.isPressed || keys.upArrowKey.isPressed, keys.sKey.isPressed || keys.downArrowKey.isPressed);
            body.SimpleMove(Vector3.ClampMagnitude(transform.right * x + transform.forward * z, 1) * Speed);

            if (mouse.leftButton.wasPressedThisFrame) Use();
            if (mouse.rightButton.wasPressedThisFrame) Throw();
        }

        static float Axis(bool plus, bool minus) => (plus ? 1 : 0) - (minus ? 1 : 0);

        /// <summary>Puts down the held object, or uses the thing in the middle of the view.</summary>
        public void Use()
        {
            if (held != null) { Release(); return; }
            var target = Target();
            if (target == null) return;
            if (target.TryGetComponent(out StoryButton button)) button.Press();
            else
            {
                held = target.GetComponent<Rigidbody>();
                held.useGravity = false;
                Physics.IgnoreCollision(body, held.GetComponent<Collider>(), true);
            }
        }

        public void Throw()
        {
            if (held == null) return;
            var thrown = held;
            Release();
            thrown.velocity = eyes.transform.forward * ThrowSpeed;
        }

        void Release()
        {
            held.useGravity = true;
            Physics.IgnoreCollision(body, held.GetComponent<Collider>(), false);
            held = null;
        }

        /// <summary>The grabbable object or button in the middle of the view.</summary>
        Component Target()
        {
            if (!Physics.Raycast(eyes.transform.position, eyes.transform.forward, out var hit, Reach)) return null;
            if (hit.collider.TryGetComponent(out StoryButton button)) return button;
            return hit.collider.GetComponentInParent<Grabbable>();
        }

        void FixedUpdate()
        {
            if (held == null) return;
            // Move with velocity, so a held object still bumps into walls and other blocks.
            var goal = eyes.transform.position + eyes.transform.forward * HoldDistance;
            held.velocity = Vector3.ClampMagnitude((goal - held.position) * 12, 8);
            held.angularVelocity = Vector3.zero;
            if (held.GetComponent<Grabbable>().readable)
                held.MoveRotation(Quaternion.Slerp(held.rotation, eyes.transform.rotation, 0.2f));
        }

        void OnGUI()
        {
            string hint;
            if (Cursor.lockState != CursorLockMode.Locked) hint = "Click to start. WASD: walk. Mouse: look. Esc: free the mouse.";
            else if (held != null) hint = "Click: put down. Right click: throw.";
            else
            {
                var target = Target();
                hint = target == null ? "" : target is StoryButton ? "Click: press" : "Click: pick up";
            }
            var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 18 };
            style.normal.textColor = Color.black;
            GUI.Label(new Rect(Screen.width / 2f - 10, Screen.height / 2f - 12, 20, 24), "+", style);
            if (hint == "") return;
            var area = new Rect(Screen.width / 2f - 300, Screen.height - 60, 600, 36);
            GUI.color = new Color(1, 1, 1, 0.8f);
            GUI.DrawTexture(area, Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(area, hint, style);
        }
    }
}
