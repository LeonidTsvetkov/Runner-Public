using System.Collections;
using UnityEngine;

namespace FPRunner
{
    public class FootstepSFX
    {
        private readonly PhysicalMovement _movement;

        private readonly AudioSource _footstepAudio;

        private readonly float _footstepDelay;
        private readonly float _minSpeed;

        public FootstepSFX(PhysicalMovement movement, AudioSource footstepAudio, float footstepDelay, float minSpeed)
        {
            _movement = movement;
            _footstepAudio = footstepAudio;
            _footstepDelay = footstepDelay;
            _minSpeed = minSpeed * minSpeed;

            _movement.StartCoroutine(FootstepLoop());
        }

        private void PlaySound()
        {
            _footstepAudio.pitch = 1f + Random.Range(-0.1f, 0.1f);
            _footstepAudio.Play();
        }

        private IEnumerator FootstepLoop()
        {
            float footstepTimer = _footstepDelay;

            while (true)
            {
                if (_movement.ActualVelocity.sqrMagnitude >= _minSpeed)
                {
                    if (footstepTimer <= 0f)
                    {
                        PlaySound();

                        footstepTimer = _footstepDelay;
                    }
                    else
                    {
                        footstepTimer -= Time.deltaTime;
                    }
                }
                else
                {
                    footstepTimer = _footstepDelay;
                }

                yield return null;
            }
        }
    } 
}