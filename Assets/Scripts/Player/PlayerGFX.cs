using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
    public class PlayerGFX : NetworkBehaviour
    {
        [SerializeField]
        private GameObject[] _objectsToHide;

        private void Start()
        {
            if (IsOwner)
            {
                for (int i = 0; i < _objectsToHide.Length; i++)
                {
                    _objectsToHide[i].SetActive(false);
                }

                return;
            }
        }
    } 
}