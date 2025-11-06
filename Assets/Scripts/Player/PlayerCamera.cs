using System.Collections;
using Unity.Netcode;
using UnityEngine;
using DG.Tweening;

namespace FPRunner
{
    public class PlayerCamera : NetworkBehaviour, IRespawnHandler
    {
        [SerializeField]
        private GameObject _cameraPrefab;
        [SerializeField]
        private Transform _orientationForward;
        [SerializeField]
        private float _cameraFollowSmoothing = 0.05f;
        [SerializeField]
        private float _sensitivityX = 3f;
        [SerializeField]
        private float _sensitivityY = 3f;

        private float _mouseX;
        private float _mouseY;
        private float _xRotation;
        private float _yRotation;
        private float _zRotation;
        private Vector3 _defaultOffset;
        private Vector3 _refVelocity;

        // TEMP
        private bool _cursorEnabled = false;

        private Transform _followTarget;

        public float DefaultFov { get; private set; }

        //private Coroutine _SmoothTilt;
        //private Coroutine _SmoothFOV;
        //private Coroutine _SmoothOffset;

        public Camera Camera { get; private set; }
        public Transform Orientation => _orientationForward.transform;

        public Modifiers SensitivityModifiers { get; private set; } = new Modifiers();

        public override void OnNetworkSpawn()
        {
            if (IsServer)
            {
                Camera = Instantiate(_cameraPrefab).GetComponent<Camera>();
                NetworkObject obj = Camera.GetComponent<NetworkObject>();
                obj.SpawnWithOwnership(OwnerClientId, true);
                AssignCameraRpc(obj.NetworkObjectId);
            }
        }
        private void OnAssignedOwnership()
        {
            if (!IsOwner)
            {
                enabled = false;
                Camera.enabled = false;

                return;
            }

            gameObject.AddComponent<AudioListener>();

            DefaultFov = Camera.fieldOfView;
            _defaultOffset = Camera.transform.position;

            if (!_cursorEnabled)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        [Rpc(SendTo.Everyone)]
        private void AssignCameraRpc(ulong networkId)
        {
            Camera = NetworkManager.Singleton.SpawnManager.SpawnedObjects[networkId].GetComponent<Camera>();
            OnAssignedOwnership();
        }
        private void OnDisable()
        {
            if (IsOwner && IsSpawned)
            {
                SetTilt(0f);
                SetFov(DefaultFov);
                SetOffset(_defaultOffset);
            }
        }

        public override void OnDestroy()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            base.OnDestroy();
        }

        private void Update()
        {
            // TEMP
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (_cursorEnabled)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                    _cursorEnabled = false;
                }
                else
                {
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    _cursorEnabled = true;
                }
            }

            Camera.transform.position = Vector3.SmoothDamp(Camera.transform.position,
                                                           _followTarget.position + _defaultOffset,
                                                           ref _refVelocity,
                                                           _cameraFollowSmoothing);

            _orientationForward.rotation = Quaternion.Euler(0f, _yRotation, 0f);
            Camera.transform.localRotation = Quaternion.Euler(_xRotation, _orientationForward.eulerAngles.y, _zRotation);
        }

        public void Initialize(Transform followTarget)
        {
            _followTarget = followTarget;
        }

        public void OnRespawn(Transform respawnPoint)
        {
            _yRotation = respawnPoint.eulerAngles.y;
            _xRotation = 0f;
        }

        public void RotateXY(Vector2 rotation)
        {
            if (enabled)
            {
                _mouseX = rotation.x;
                _mouseY = rotation.y;

                _yRotation += _mouseX * _sensitivityX * SensitivityModifiers.CurrentModifier;
                _xRotation -= _mouseY * _sensitivityY * SensitivityModifiers.CurrentModifier;

                _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);
            }
        }

        public void SetOffset(Vector3 offset)
        {
            _defaultOffset = offset;
        }
        public void SetOffset(Vector3 offset, float overTime)
        {
            //if (_SmoothOffset != null)
            //    StopCoroutine(_SmoothOffset);

            //_SmoothOffset = StartCoroutine(SmoothOffset(offset, overTime));

            DOTween.To(() => _defaultOffset, x => _defaultOffset = x, offset, overTime);
        }

        public void SetTilt(float tilt)
        {
            _zRotation = tilt;
        }
        public void SetTilt(float tilt, float overTime)
        {
            //if (_SmoothTilt != null)
            //    StopCoroutine(_SmoothTilt);

            //_SmoothTilt = StartCoroutine(SmoothTilt(tilt, overTime));

            DOTween.To(() => _zRotation, x => _zRotation = x, tilt, overTime);
        }

        public void SetFov(float fov)
        {
            Camera.fieldOfView = fov;
        }
        public void SetFov(float fov, float overTime)
        {
            //if (_SmoothFOV != null)
            //    StopCoroutine(_SmoothFOV);

            //_SmoothFOV = StartCoroutine(SmoothFOV(fov, overTime));

            Camera.DOFieldOfView(fov, overTime);
        }

        /*private IEnumerator SmoothTilt(float tiltTo, float time)
        {
            float tTilt = 0f;

            float startZ = _zRotation;

            while (tTilt < 1f)
            {
                tTilt += Time.deltaTime / time;

                _zRotation = Mathf.Lerp(startZ, tiltTo, tTilt);

                yield return null;
            }

            _SmoothTilt = null;
        }
        private IEnumerator SmoothFOV(float fovTo, float time)
        {
            float tFov = 0f;

            float startFov = Camera.fieldOfView;

            while (tFov < 1f)
            {
                tFov += Time.deltaTime / time;

                Camera.fieldOfView = Mathf.Lerp(startFov, fovTo, tFov);

                yield return null;
            }

            _SmoothFOV = null;
        }
        private IEnumerator SmoothOffset(Vector3 offset, float time)
        {
            float t = 0f;

            Vector3 startOffset = _defaultOffset;

            while (t < 1f)
            {
                t += Time.deltaTime / time;

                _defaultOffset = Vector3.Lerp(startOffset, offset, t);

                yield return null;
            }

            _SmoothOffset = null;
        }*/
    } 
}