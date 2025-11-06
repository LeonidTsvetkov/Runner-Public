using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

namespace FPRunner
{
	public class JumpOverrideEvent
	{
		private readonly UnityEvent<Vector3> _event = new UnityEvent<Vector3>();
		public int EventCount { get; private set; }

		public void Invoke(Vector3 force)
		{
			_event.Invoke(force);
		}
		public void AddListener(UnityAction<Vector3> call)
		{
			_event.AddListener(call);
			EventCount++;
		}
		public void RemoveListener(UnityAction<Vector3> call)
		{
			_event.RemoveListener(call);
			EventCount--;
		}
		public void RemoveAllListeners()
		{
			_event.RemoveAllListeners();
			EventCount = 0;
		}
	}
	public abstract class Jumping : NetworkBehaviour
	{
		public event Action<Vector3> Jumped;
		public event Action JumpCountReset;

		public JumpOverrideEvent JumpOverride = new JumpOverrideEvent();

		protected int jumpsMade;

		public int JumpsMade => jumpsMade;
		public int MaxJumps { get; protected set; }

		public Modifiers JumpForceModifiers { get; private set; } = new Modifiers();

        public override void OnNetworkSpawn()
        {
            if (!IsOwner)
                enabled = false;
        }

        public void Jump(Vector3 force)
		{
			if (enabled)
			{
                Vector3 finalForce = force * JumpForceModifiers.CurrentModifier;

                if (JumpOverride.EventCount <= 0)
                {
                    OnJumpStart(finalForce);
                }
                else
                {
                    JumpOverride.Invoke(finalForce);
                }
            }
        }

		public void ForcedJump(Vector3 force)
		{
            OnJumpStart(force * JumpForceModifiers.CurrentModifier);
        }

		public void StopJump()
		{
			OnJumpStop();
		}

		public void SetJumpCount(int count)
		{
			jumpsMade = count;

			if (count == 0)
				JumpCountReset?.Invoke();
		}
		public void AddExtraJump(int amountOfJumps)
		{
			MaxJumps += amountOfJumps;
		}
		public void RemoveExtraJump(int amountOfJumps)
		{
			MaxJumps -= amountOfJumps;

			if (MaxJumps < 0)
				MaxJumps = 0;
		}

		protected virtual void OnJumpStart(Vector3 force)
		{
            jumpsMade++;

            Jumped?.Invoke(force);
        }
		protected virtual void OnJumpStop() { }
	} 
}