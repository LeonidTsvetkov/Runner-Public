using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
    public class PickupAbilityBase : PickupBase
    {
        [SerializeField]
        private AbilityData _ability;

        protected override void OnPickup(GameObject whoPickedUp)
        {
            if (whoPickedUp.TryGetComponent(out AbilityController controller))
            {
                controller.SetActiveAbility(_ability);
            }
        }
    }
}