using Unity.Netcode;
using UnityEngine;

namespace FPRunner.Deprecated
{
    public class PlayerCamera : NetworkBehaviour
    {
        [SerializeField]
        private Camera _camera;
        [SerializeField]
        private Transform _bodyToRotate;
        [SerializeField]
        private float _sensitivityX = 100f;
        [SerializeField]
        private float _sensitivityY = 100f;

        [SerializeField]
        private WallRun _wallRun;

        private float mouseX;
        private float mouseY;
        private float xRotation;
        private float yRotation;

        public PlayerController PlayerController { get; private set; }

        private void Awake()
        {
            PlayerController = GetComponent<PlayerController>();
        }

        private void OnEnable()
        {
            PlayerController.RespawnableObject.Respawned += OnRespawned;
        }
        private void OnDisable()
        {
            PlayerController.RespawnableObject.Respawned -= OnRespawned;
        }

        private void OnRespawned(Transform point)
        {
            yRotation = point.eulerAngles.y;
        }

        private void Start()
        {
            if (!IsOwner)
            {
                _camera.gameObject.SetActive(false);
                Destroy(this);

                return;
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            _camera.transform.localRotation = Quaternion.Euler(xRotation, 0f, _wallRun.Tilt);
            _bodyToRotate.rotation = Quaternion.Euler(0f, yRotation, 0f);
        }

        public void Rotate(Vector2 rotation)
        {
            mouseX = rotation.x;
            mouseY = rotation.y;

            yRotation += mouseX * _sensitivityX;
            xRotation -= mouseY * _sensitivityY;

            xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        }
    } 
}