using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
	public class PlayerAnimations : NetworkBehaviour
	{
		private Animator _animator;

        [SerializeField]
        private PhysicalMovement _movement;
        [SerializeField]
        private Slide _slide;
        [SerializeField]
        private WallRun _wallRun;
        [SerializeField, Range(0.05f, 0.5f)]
        private float _speedChangeDelta = 0.2f;

        private Vector3 _localSpaceMovement;

        private float _currentMoveX;
        private float _currentMoveY;

        public override void OnNetworkSpawn()
        {
            _animator = GetComponent<Animator>();

            if (!IsOwner)
            {
                enabled = false;
                return;
            }

            if (_movement != null)
            {
                _movement.Airborne += OnAirborne;
                _movement.Landed += OnLanded;
            }

            if (_slide != null)
            {
                _slide.Started += OnSlideStarted;
                _slide.Stopped += OnSlideStopped;
            }

            if (_wallRun != null)
            {
                _wallRun.Started += OnWallRunStarted;
                _wallRun.Stopped += OnWallRunStopped;
            }
        }

        public override void OnNetworkDespawn()
        {
            if (_movement != null)
            {
                _movement.Airborne -= OnAirborne;
                _movement.Landed -= OnLanded;
            }

            if (_slide != null)
            {
                _slide.Started -= OnSlideStarted;
                _slide.Stopped -= OnSlideStopped;
            }

            if (_wallRun != null)
            {
                _wallRun.Started -= OnWallRunStarted;
                _wallRun.Stopped -= OnWallRunStopped;
            }
        }
        private void FixedUpdate()
        {
            _localSpaceMovement = transform.InverseTransformDirection(_movement.ActualVelocity);

            if (Mathf.Abs(_localSpaceMovement.x - _currentMoveX) >= _speedChangeDelta)
                SetMovementX(_localSpaceMovement.x);
            if (Mathf.Abs(_localSpaceMovement.z - _currentMoveY) >= _speedChangeDelta)
                SetMovementY(_localSpaceMovement.z);
        }

        private void SetMovementX(float x)
        {
            _animator.SetFloat("MoveX", x);
            _currentMoveX = x;
        }
        private void SetMovementY(float y)
        {
            _animator.SetFloat("MoveY", y);
            _currentMoveY = y;
        }

        private void OnWallRunStopped()
        {
            
        }
        private void OnWallRunStarted()
        {
            
        }
        private void OnSlideStopped()
        {
            _animator.SetBool("IsSliding", false);
        }
        private void OnSlideStarted()
        {
            _animator.SetBool("IsSliding", true);
        }
        private void OnLanded(GameObject gameObject, float timeInAir)
        {
            _animator.SetBool("IsGrounded", true);
        }
        private void OnAirborne()
        {
            _animator.SetBool("IsGrounded", false);
        }

        /*private void OnSlideStopped()
        {
            OnSlideStoppedRpc();
        }

        private void OnSlideStarted()
        {
            OnSlideStartedRpc();
        }

        private void OnLanded()
        {
            OnLandedRpc();
        }

        private void OnAirborne()
        {
            OnAirborneRpc();
        }

        [Rpc(SendTo.Everyone)]
        private void OnSlideStoppedRpc()
        {
            _animator.SetBool("IsSliding", false);
        }
        [Rpc(SendTo.Everyone)]
        private void OnSlideStartedRpc()
        {
            _animator.SetBool("IsSliding", true);
        }
        [Rpc(SendTo.Everyone)]
        private void OnLandedRpc()
        {
            _animator.SetBool("IsGrounded", true);
        }
        [Rpc(SendTo.Everyone)]
        private void OnAirborneRpc()
        {
            _animator.SetBool("IsGrounded", false);
        }*/
    } 
}