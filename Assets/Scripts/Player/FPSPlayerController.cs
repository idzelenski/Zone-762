using UnityEngine;

namespace Zone762
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class FPSPlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 6.2f;
        [SerializeField] private float sprintSpeed = 8.4f;
        [SerializeField] private float jumpHeight = 1.25f;
        [SerializeField] private float gravity = -22f;
        [Header("Look")]
        [SerializeField] private float mouseSensitivity = 2.2f;
        [SerializeField] private float mobileLookSensitivity = 0.12f;
        [SerializeField] private float minPitch = -82f;
        [SerializeField] private float maxPitch = 82f;

        private CharacterController _character;
        private Transform _camera;
        private Vector3 _verticalVelocity;
        private float _pitch;
        private bool _mobileJump;
        private bool _mobileFire;
        private bool _mobileReload;

        public bool IsMobileInput { get; private set; }
        public bool IsFiring => _mobileFire;
        public bool ReloadRequested { get; private set; }

        private void Awake()
        {
            _character = GetComponent<CharacterController>();
            IsMobileInput = Application.isMobilePlatform || (Input.touchSupported && !Application.isEditor);
        }

        private void Start()
        {
            if (!IsMobileInput)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        public void SetCamera(Transform cameraTransform) { _camera = cameraTransform; }

        private void Update()
        {
            if (_camera == null || _character == null) return;
            Vector2 moveInput;
            Vector2 lookInput;
            bool jump;
            bool sprint;
            if (IsMobileInput)
            {
                ReadMobileInput(out moveInput, out lookInput, out jump);
                sprint = false;
            }
            else
            {
                moveInput = Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);
                lookInput = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * mouseSensitivity;
                jump = Input.GetButtonDown("Jump");
                sprint = Input.GetKey(KeyCode.LeftShift);
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }
                if (Cursor.lockState != CursorLockMode.Locked && Input.GetMouseButtonDown(0))
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
            }

            transform.Rotate(Vector3.up, lookInput.x, Space.Self);
            _pitch = Mathf.Clamp(_pitch - lookInput.y, minPitch, maxPitch);
            _camera.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            Vector3 planar = (transform.right * moveInput.x + transform.forward * moveInput.y) * (sprint ? sprintSpeed : walkSpeed);
            if (_character.isGrounded && _verticalVelocity.y < 0f) _verticalVelocity.y = -2f;
            if (jump && _character.isGrounded) _verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            _verticalVelocity.y += gravity * Time.deltaTime;
            _character.Move((planar + _verticalVelocity) * Time.deltaTime);

            if (_mobileReload)
            {
                ReloadRequested = true;
                _mobileReload = false;
            }
        }

        private void ReadMobileInput(out Vector2 move, out Vector2 look, out bool jump)
        {
            move = Vector2.zero;
            look = Vector2.zero;
            jump = false;
            _mobileFire = false;
            _mobileJump = false;
            Vector2 stickCenter = new Vector2(Screen.width * 0.18f, Screen.height * 0.19f);
            float stickRadius = Mathf.Min(Screen.width, Screen.height) * 0.14f;
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                Vector2 pos = touch.position;
                if (pos.x < Screen.width * 0.48f)
                {
                    move = Vector2.ClampMagnitude((pos - stickCenter) / Mathf.Max(1f, stickRadius), 1f);
                }
                else if (pos.y < Screen.height * 0.22f && pos.x > Screen.width * 0.78f)
                {
                    _mobileFire = true;
                }
                else if (pos.y < Screen.height * 0.42f && pos.x > Screen.width * 0.76f)
                {
                    _mobileJump = true;
                }
                else if (pos.y < Screen.height * 0.62f && pos.x > Screen.width * 0.76f)
                {
                    _mobileReload = touch.phase == TouchPhase.Began;
                }
                else if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
                {
                    look += touch.deltaPosition * mobileLookSensitivity;
                }
            }
            jump = _mobileJump;
        }

        public void ConsumeReloadRequest() { ReloadRequested = false; }
    }
}
