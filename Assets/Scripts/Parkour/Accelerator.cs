using System.Collections;
using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
	public class Accelerator : NetworkBehaviour
	{
        [SerializeField]
        private float _speedMultiplier = 2f;
        [SerializeField]
        private float _smoothingMultiplier = 0.3f;

        private Modifier _speedModifier;
        private Modifier _smoothingModifier;

        private PhysicalMovement _movement;

        private bool _initialized;

        public override void OnNetworkSpawn()
        {
            if (!TryGetComponent(out Collider collider) || !collider.isTrigger)
            {
                Debug.LogWarning($"Object [{gameObject.name}] has no trigger collider.");
            }
        }

        protected override void OnNetworkPostSpawn()
        {
            _speedModifier = new Modifier(ModifierType.Multiply, _speedMultiplier);
            _smoothingModifier = new Modifier(ModifierType.Set, _smoothingMultiplier);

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

                _movement.SpeedModifiers.RemoveModifier(_speedModifier);
                _movement.SmoothingModifiers.RemoveModifier(_smoothingModifier);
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

                        Unsubscribe();
                    }
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            _movement.SmoothingModifiers.AddModifier(_smoothingModifier);
            _movement.SpeedModifiers.AddModifier(_speedModifier);
            
        }
        private void OnTriggerExit(Collider other)
        {
            if (_movement.Grounded)
            {
                _movement.SpeedModifiers.RemoveModifier(_speedModifier);
                _movement.SmoothingModifiers.RemoveModifier(_smoothingModifier);
            }
            else
                _movement.Landed += OnLanded;
        }

        private void OnLanded(GameObject gameObject, float timeInAir)
        {
            _movement.SpeedModifiers.RemoveModifier(_speedModifier);
            _movement.SmoothingModifiers.RemoveModifier(_smoothingModifier);

            _movement.Landed -= OnLanded;
        }
    }
}