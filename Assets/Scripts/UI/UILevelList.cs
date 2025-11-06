using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FPRunner.UI
{
	public class UILevelList : MonoBehaviour
	{
        private List<UILevel> _levelList = new List<UILevel>();

        private	void Start()
        {
            _levelList = GetComponentsInChildren<UILevel>().ToList();

            gameObject.SetActive(false);
        }

        public void PopulateList(StageData stageData)
		{
            if (stageData.Scenes.Names.Length > _levelList.Count)
            {
                Debug.LogError("Stage Data has more scenes than there are available.");
                return;
            }

            for (int i = 0; i < stageData.Scenes.Names.Length; i++)
            {
                _levelList[i].Initialize(stageData.Scenes.Names[i]);
            }
		}
	} 
}