using System.Collections;
using UnityEngine;

namespace FPRunner
{
    public class PhysicalJumping : Jumping
    {
        [SerializeField]
        private PhysicalMovement _physicalMovement;
        [SerializeField]
        private float _jumpTimeBuffer = 0.1f;

        public PhysicalMovement Movement => _physicalMovement;

        private Coroutine _JumpBuffer;
        private Coroutine _AddJumpOnAirborne;

        private void OnEnable()
        {
            _physicalMovement.Landed += OnLanded;
            _physicalMovement.Airborne += OnAirborne;

            SetJumpCount(0);
        }

        private void OnAirborne()
        {
            if (_AddJumpOnAirborne != null)
                StopCoroutine(_AddJumpOnAirborne);

            _AddJumpOnAirborne = StartCoroutine(AddJumpOnAirborne());
        }

        private void OnDisable()
        {
            _physicalMovement.Landed -= OnLanded;
            _physicalMovement.Airborne -= OnAirborne;
        }

        protected override void OnJumpStart(Vector3 force)
        {
            if (jumpsMade < MaxJumps && (_physicalMovement.LastGroundedTime < _jumpTimeBuffer || jumpsMade > 0))
            {
                _physicalMovement.gravityForce = force;

                base.OnJumpStart(force);
            }
            else
            {
                if (_JumpBuffer != null)
                    _physicalMovement.StopCoroutine(_JumpBuffer);

                _JumpBuffer = StartCoroutine(JumpBuffer(force));
            }
        }

        protected override void OnJumpStop()
        {
            _physicalMovement.gravityForce.y = 0f;
        }

        private void OnLanded(GameObject gameObject, float timeInAir)
        {
            SetJumpCount(0);

            if (_AddJumpOnAirborne != null)
            {
                StopCoroutine(_AddJumpOnAirborne);
                _AddJumpOnAirborne = null;
            }
        }

        private IEnumerator JumpBuffer(Vector3 jumpForce)
        {
            float timer = _jumpTimeBuffer;

            while (timer > 0f)
            {
                timer -= Time.deltaTime;

                if (_physicalMovement.Grounded)
                {
                    Jump(jumpForce);
                    break;
                }

                yield return null;
            }

            _JumpBuffer = null;
        }
        private IEnumerator AddJumpOnAirborne()
        {
            float timer = _jumpTimeBuffer;

            while (timer > 0f)
            {
                timer -= Time.deltaTime;

                yield return null;
            }

            SetJumpCount(1);

            _AddJumpOnAirborne = null;
        }
    }
}