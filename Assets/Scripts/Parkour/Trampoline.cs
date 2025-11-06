using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
    public class Trampoline : NetworkBehaviour
    {
        [SerializeField]
        private float _jumpForce;

        private PhysicalMovement _movement;
        private Jumping _jump;

        private bool _initialized;

        protected override void OnNetworkPostSpawn()
        {
            _initialized = true;

            Subscribe();
        }

        private void Subscribe()
        {
            LevelManager.Instance.LevelStateChanged += OnLevelStateChanged;
        }
        private void Unsubscribe()
        {
            LevelManager.Instance.LevelStateChanged -= OnLevelStateChanged;
        }
        private void OnDisable()
        {
            if (_initialized)
            {
                Unsubscribe();
            }
        }

        private void OnLevelStateChanged(LevelState state)
        {
            if (state == LevelState.Started)
            {
                foreach (PhysicalMovement movement in FindObjectsByType<PhysicalMovement>(FindObjectsSortMode.None))
                {
                    if (movement.IsOwner)
                    {
                        _movement = movement;
                        _jump = movement.GetComponent<Jumping>();

                        _movement.Landed += OnLanded;

                        Unsubscribe();
                    }
                }
            }
        }

        private void OnLanded(GameObject gameObject, float timeInAir)
        {
            if (gameObject != null && gameObject == this.gameObject && timeInAir > 0.5f)
            {
                _jump.SetJumpCount(0);
                _jump.ForcedJump(Vector3.up * _jumpForce);
            }
        }
    } 
}