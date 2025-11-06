using System;
using System.Collections;
using UnityEngine;

namespace FPRunner
{
	public class RunningSpeedBoost
	{
		public event Action Activated;
		public event Action Deactivated;

		private readonly PhysicalMovement _movement;
		private readonly float _sprintTime;
		private readonly float _speedMultiplier;
		private readonly float _speedThreshold;

		private Coroutine _coroutine;
		private readonly Modifier _speedModifier;

		public RunningSpeedBoost(PhysicalMovement movement, float speedMultiplier, float sprintTime, float speedThreshold)
		{
			_movement = movement;
			_speedMultiplier = speedMultiplier;
			_sprintTime = sprintTime;
            _speedThreshold = speedThreshold * speedThreshold;

			_speedModifier = new Modifier(ModifierType.Multiply, 1f);

			_movement.SpeedModifiers.AddModifier(_speedModifier);

            _coroutine = _movement.StartCoroutine(RunningLoop());
		}

		public void ResetBoost()
		{
			if (_coroutine != null)
				_movement.StopCoroutine(_coroutine);
			_coroutine = _movement.StartCoroutine(RunningLoop());
        }

        private IEnumerator RunningLoop()
		{
			while (true)
			{
                float runningTime = 0f;

                _movement.SpeedModifiers.SetModifierValue(_speedModifier, 1f);

				Deactivated?.Invoke();

                while (runningTime < _sprintTime)
				{
                    yield return new WaitForFixedUpdate();

					if (_movement.ActualVelocity.sqrMagnitude >= _speedThreshold)
					{
						if (_movement.Grounded)
							runningTime += Time.deltaTime;
					}
					else
					{
						runningTime = 0f;
					}
				}

                _movement.SpeedModifiers.SetModifierValue(_speedModifier, _speedMultiplier);

				Activated?.Invoke();

                while (_movement.ActualVelocity.sqrMagnitude >= _speedThreshold)
                {
                    yield return new WaitForFixedUpdate();
                }
            }
		}
	} 
}