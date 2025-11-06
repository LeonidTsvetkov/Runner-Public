using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
    public struct AbilityPoolEntry : INetworkSerializable, IEquatable<AbilityPoolEntry>
    {
        public AbilityType Type;
        public ulong NetworkObjectId;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Type);
            serializer.SerializeValue(ref NetworkObjectId);
        }

        public bool Equals(AbilityPoolEntry other)
        {
            return Type == other.Type && NetworkObjectId == other.NetworkObjectId;
        }

        public override bool Equals(object obj)
        {
            return obj is AbilityPoolEntry other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Type, NetworkObjectId);
        }
    }

    public class CachedAbility
    {
        public ulong id;
        public AbilityBase ability;
        public bool isActive = false;

        public CachedAbility(AbilityBase ability, ulong id)
        {
            this.ability = ability;
            this.id = id;
        }
    }

    public class AbilityPoolManager : NetworkSingleton<AbilityPoolManager>
    {
        [SerializeField]
        private AbilityDatabase _abilityDatabase;
        private readonly Dictionary<AbilityType, List<CachedAbility>> _abilityPools = new Dictionary<AbilityType, List<CachedAbility>>();

        private readonly NetworkList<AbilityPoolEntry> _networkedPool = new NetworkList<AbilityPoolEntry>();

        public override void OnNetworkSpawn()
        {
            if (IsServer)
                InitializePool();
            //else
            //    StartCoroutine(RegisterClientAbilities());
        }

        private void InitializePool()
        {
            foreach (AbilityData abilityData in _abilityDatabase.Abilities)
            {
                List<CachedAbility> pool = new List<CachedAbility>();
                for (int i = 0; i < 4; i++)
                {
                    AbilityBase newAbility = SpawnAbility(abilityData);
                    pool.Add(new CachedAbility(newAbility, newAbility.NetworkObjectId));

                    newAbility.Initialize(i);

                    _networkedPool.Add(new AbilityPoolEntry
                    {
                        Type = abilityData.Type,
                        NetworkObjectId = newAbility.NetworkObjectId
                    });
                }
                _abilityPools[abilityData.Type] = pool;
            }
        }

        public CachedAbility GetAbility(AbilityType type)
        {
            if (_abilityPools.TryGetValue(type, out List<CachedAbility> pool))
            {
                CachedAbility cachedAbility = null;

                for (int i = 0; i < pool.Count; i++)
                {
                    if (!pool[i].isActive)
                    {
                        cachedAbility = pool[i];
                        break;
                    }
                }

                cachedAbility ??= pool[0];

                cachedAbility.isActive = true;
                cachedAbility.ability.OnAbilityCompleted += ReturnAbility;

                //Debug.Log("Ability Taken: " + cachedAbility.id);

                return cachedAbility;
            }
            return null;
        }
        public void ReturnAbility(AbilityBase ability, int indexInPool)
        {
            ability.OnAbilityCompleted -= ReturnAbility;
            _abilityPools[ability.Data.Type][indexInPool].isActive = false;

            //Debug.Log("Ability Returned: " + _abilityPools[ability.Data.Type][indexInPool].id);
        }

        private AbilityBase SpawnAbility(AbilityData abilityData)
        {
            GameObject abilityObj = Instantiate(abilityData.Prefab, new Vector3(0f, 0f, 9999f), Quaternion.identity, transform);
            abilityObj.GetComponent<NetworkObject>().Spawn();
            return abilityObj.GetComponent<AbilityBase>();
        }
        /*private IEnumerator RegisterClientAbilities()
        {
            foreach (AbilityPoolEntry entry in _networkedPool)
            {
                while (!NetworkManager.Singleton.SpawnManager.SpawnedObjects.ContainsKey(entry.NetworkObjectId))
                {
                    yield return null;
                }

                NetworkObject netObj = NetworkManager.Singleton.SpawnManager.SpawnedObjects[entry.NetworkObjectId];
                AbilityBase ability = netObj.GetComponent<AbilityBase>();

                if (!_abilityPools.ContainsKey(entry.Type))
                    _abilityPools[entry.Type] = new List<CachedAbility>();

                _abilityPools[entry.Type].Add(new CachedAbility(ability, netObj.NetworkObjectId));
            }
        }*/
    } 
}