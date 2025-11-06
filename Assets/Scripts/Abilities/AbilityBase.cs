using System;
using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
	public abstract class AbilityBase : NetworkBehaviour
	{
        public Action<AbilityBase, int> OnAbilityCompleted;

        protected int IndexInPool { get; private set; }

        [SerializeField]
		private AbilityData _data;
		public AbilityData Data => _data;

		protected abstract bool CanUse(NetworkObject caster);

        public void Initialize(int indexInPool)
        {
            IndexInPool = indexInPool;
        }

        public bool TryActivate(NetworkObject caster)
        {
            if (CanUse(caster))
            {
                OnActivate(caster);

                return true;
            }

            return false;
        }

        protected abstract void OnActivate(NetworkObject caster);
	}
}