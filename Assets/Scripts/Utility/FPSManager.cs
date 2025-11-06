using UnityEngine;

namespace FPRunner.Utility
{
	public class FPSManager : MonoBehaviour
	{
		[SerializeField]
        [Range(15, 200)]
		private int _targetFPS = 60;

        private void Start()
        {
            Application.targetFrameRate = _targetFPS;
        }

        private void OnValidate()
        {
            Application.targetFrameRate = _targetFPS;
        }
    } 
}