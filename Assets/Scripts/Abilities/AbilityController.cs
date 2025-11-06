using System.Collections;
using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
	public class AbilityController : NetworkBehaviour
	{
        public PlayerCamera PlayerCamera { get; private set; }

        private AbilityData _activeAbility;

        public override void OnNetworkSpawn()
        {
            PlayerCamera = GetComponent<PlayerCamera>();

            if (!IsOwner)
            {
                enabled = false;
                return;
            }
        }

        public void SetActiveAbility(AbilityData ability)
        {
            _activeAbility = ability;
        }

        public void RemoveActiveAbility()
        {
            _activeAbility = null;
        }

        [Rpc(SendTo.Owner)]
        public void RemoveActiveAbilityRpc()
        {
            RemoveActiveAbility();
        }

        public void UseActiveAbility()
        {
            if (_activeAbility != null && enabled)
            {
                if (IsServer)
                    UseActive(NetworkObject, _activeAbility.Type);
                else
                    UseAbilityRpc(NetworkObjectId, _activeAbility.Type);
            }
        }

        private void UseActive(NetworkObject player, AbilityType abilityType)
        {
            AbilityBase ability = AbilityPoolManager.Instance.GetAbility(abilityType).ability;

            if (ability != null)
            {
                if (ability.TryActivate(player))
                {
                    if (IsOwner)
                    {
                        RemoveActiveAbility();
                    }
                    else
                    {
                        RemoveActiveAbilityRpc();
                    }
                }
            }
        }

        [Rpc(SendTo.Server)]
        private void UseAbilityRpc(ulong playerId, AbilityType ability)
        {
            UseActive(NetworkManager.Singleton.SpawnManager.SpawnedObjects[playerId], ability);
        }
    }
}