using UnityEngine;

namespace FPRunner
{
    public class BreakableObject : MonoBehaviour, IInteractable
    {
        public void OnInteract(GameObject interactor)
        {
            gameObject.SetActive(false);
        }
    }
}