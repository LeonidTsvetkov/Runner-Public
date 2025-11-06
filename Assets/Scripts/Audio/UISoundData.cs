using UnityEngine;

namespace FPRunner.UI
{
    [CreateAssetMenu(fileName = "UI_Sounds", menuName = "FPRunner/Audio/UI Sound Data")]
    public class UISoundData : ScriptableObject
	{
        [SerializeField]
        private AudioClip _hover;
        [SerializeField]
        private AudioClip _pressed;

        public AudioClip Hover => _hover;
        public AudioClip Pressed => _pressed;
    } 
}