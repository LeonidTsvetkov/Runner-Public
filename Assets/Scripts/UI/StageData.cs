using UnityEngine;
using Udar.SceneManager;

namespace FPRunner.UI
{
	[CreateAssetMenu(fileName = "StageData", menuName = "FPRunner/UI/Stage Data")]
	public class StageData : ScriptableObject
	{
		[SerializeField]
		private SceneFieldComposite _scenes;

		public SceneFieldComposite Scenes => _scenes;
	} 
}