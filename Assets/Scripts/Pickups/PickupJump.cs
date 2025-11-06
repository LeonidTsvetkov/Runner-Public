using System.Collections.Generic;
using UnityEngine;

namespace FPRunner
{
    public class PickupJump : PickupBase
    {
        [SerializeField, Min(1)]
        private int _jumpsToAdd = 1;

        private int _jumpsAdded;

        private PhysicalJumping _activePlayerJump;

        protected override void OnPickup(GameObject whoPickedUp)
        {
            if (whoPickedUp.TryGetComponent(out PhysicalJumping jumping))
            {
                if (_activePlayerJump == null)
                {
                    _activePlayerJump = jumping;

                    jumping.JumpCountReset += OnJumpCountReset;
                    jumping.Movement.Landed += OnLanded;
                }

                _activePlayerJump.AddExtraJump(_jumpsToAdd);
                _jumpsAdded += _jumpsToAdd;
            }
        }

        private void OnJumpCountReset()
        {
            OnLanded(null, 0f);
        }

        public override void OnDestroy()
        {
            base.OnDestroy();

            if (_activePlayerJump != null)
            {
                _activePlayerJump.JumpCountReset -= OnJumpCountReset;
                _activePlayerJump.Movement.Landed -= OnLanded;
            }
        }

        private void OnLanded(GameObject gameObject, float timeInAir)
        {
            if (_activePlayerJump != null)
            {
                _activePlayerJump.RemoveExtraJump(_jumpsAdded);

                _activePlayerJump.JumpCountReset -= OnJumpCountReset;
                _activePlayerJump.Movement.Landed -= OnLanded;

                _activePlayerJump = null;
                _jumpsAdded = 0;
            }
        }
    }
}