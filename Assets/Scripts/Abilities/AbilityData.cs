using System;
using UnityEngine;
using UnityEngine.UI;

namespace FPRunner
{
    public enum AbilityType
    {
        GrapplingHook
    }

    [CreateAssetMenu(fileName = "AbilityData", menuName = "FPRunner/Abilities/Ability Data")]
    public class AbilityData : ScriptableObject
	{
        [SerializeField]
        private AbilityType _type;
        [SerializeField]
        private string _name;
        [SerializeField]
        private GameObject _prefab;
        [SerializeField]
        private Image _uiImage;

        public AbilityType Type => _type;
        public string Name => _name;
        public GameObject Prefab => _prefab;
        public Image UIImage => _uiImage;
	}
}