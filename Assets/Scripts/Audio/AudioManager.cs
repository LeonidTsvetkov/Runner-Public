using FPRunner.UI;
using UnityEngine;

namespace FPRunner
{
	public class AudioManager : Singleton<AudioManager>
	{
		[SerializeField]
		private UISoundData _uiSoundData;

		private AudioSource _audioSource2D;

		public AudioSource AudioSource2D => _audioSource2D;
		public UISoundData UISounds => _uiSoundData;

        protected override void Awake()
        {
			base.Awake();

            _audioSource2D = GetComponent<AudioSource>();
        }

		public void PlaySound2D(AudioClip clip, float volumeScale = 1.0f)
		{
			_audioSource2D.PlayOneShot(clip, volumeScale);
		}
	}
}