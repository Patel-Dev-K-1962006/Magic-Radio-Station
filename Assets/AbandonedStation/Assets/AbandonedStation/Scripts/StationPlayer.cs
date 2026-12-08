using UnityEngine;

namespace AbandonedStation
{
    /// First-person controller + footsteps + head bob + "look at it and press E" interaction.
    [RequireComponent(typeof(CharacterController))]
    public class StationPlayer : MonoBehaviour
    {
        public static StationPlayer Instance { get; private set; }

        public Transform cam;
        public float walkSpeed = 2.4f;
        public float sprintSpeed = 4.0f;
        public float lookSensitivity = 2.5f;
        public float gravity = -18f;
        public float interactRange = 2.8f;

        CharacterController cc;
        AudioSource steps;
        AudioClip stepClip;
        float pitch, verticalVelocity, stride, bobPhase;

        void Awake()
        {
            Instance = this;
            cc = GetComponent<CharacterController>();
            stepClip = StationAudio.Footstep();
            steps = gameObject.AddComponent<AudioSource>();
            steps.spatialBlend = 0f;
            steps.playOnAwake = false;
            SetCursorLocked(true);
        }

        void Update()
        {
            if (StationInput.EscapePressed) SetCursorLocked(false);
            else if (StationInput.ClickPressed && Cursor.lockState != CursorLockMode.Locked) SetCursorLocked(true);

            if (Cursor.lockState != CursorLockMode.Locked) { StationHud.SetPrompt(null); return; }

            // look
            Vector2 look = StationInput.Look() * lookSensitivity;
            transform.Rotate(0f, look.x, 0f);
            pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);

            // move
            bool sprint = StationInput.Sprint;
            Vector2 m = StationInput.Move();
            Vector3 move = transform.right * m.x + transform.forward * m.y;
            if (move.sqrMagnitude > 1f) move.Normalize();
            move *= sprint ? sprintSpeed : walkSpeed;

            if (cc.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += gravity * Time.deltaTime;
            Vector3 motion = move;
            motion.y = verticalVelocity;
            cc.Move(motion * Time.deltaTime);

            // footsteps + bob
            float speed = move.magnitude;
            stride += speed * Time.deltaTime;
            bobPhase += speed * Time.deltaTime * 4.2f;
            if (stride > 1.7f && cc.isGrounded)
            {
                stride = 0f;
                steps.pitch = Random.Range(0.88f, 1.1f);
                steps.PlayOneShot(stepClip, sprint ? 0.45f : 0.3f);
            }
            if (cam != null)
            {
                cam.localEulerAngles = new Vector3(pitch, 0f, 0f);
                cam.localPosition = new Vector3(0f, 1.6f + Mathf.Sin(bobPhase) * 0.022f * Mathf.Clamp01(speed / walkSpeed), 0f);
            }

            Interact();
        }

        void Interact()
        {
            if (cam == null) return;
            string prompt = null;
            RaycastHit hit;
            if (Physics.Raycast(cam.position, cam.forward, out hit, interactRange, ~0, QueryTriggerInteraction.Ignore))
            {
                var slot = hit.collider.GetComponentInParent<PuzzleSlot>();
                if (slot != null)
                {
                    prompt = slot.Prompt;
                    if (StationInput.InteractPressed) slot.Cycle();
                }
                else
                {
                    var door = hit.collider.GetComponentInParent<MaintenanceDoor>();
                    if (door != null) prompt = door.Prompt;
                }
            }
            StationHud.SetPrompt(prompt);
        }

        static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
