using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace FPRunner
{
    [CreateAssetMenu(fileName = "AbilityDatabase", menuName = "FPRunner/Abilities/Ability Database")]
    public class AbilityDatabase : ScriptableObject
    {
        [SerializeField]
        private List<AbilityData> _abilities = new List<AbilityData>();

        private Dictionary<AbilityType, AbilityData> _abilityLookup;

        public List<AbilityData> Abilities => _abilities;

        private void Awake()
        {
            Initialize();
        }
#if UNITY_EDITOR
        private void OnEnable()
        {
            Initialize();
        }
#endif
        public void Initialize()
        {
            _abilityLookup = _abilities.ToDictionary(a => a.Type, a => a);

            List<AbilityData> _checkedAbilities = new List<AbilityData>();

            for (int i = 0; i < _abilities.Count; i++)
            {
                if (_checkedAbilities.FindIndex(a => a.Type == _abilities[i].Type) == -1)
                {
                    _checkedAbilities.Add(_abilities[i]);
                }
                else
                    Debug.LogError($"Duplicate ability type in database: {_abilities[i].Type}");
            }
        }

        public AbilityData GetAbility(AbilityType type)
        {
            if (_abilityLookup.TryGetValue(type, out AbilityData ability))
            {
                return ability;
            }
            return null;
        }
    }
}