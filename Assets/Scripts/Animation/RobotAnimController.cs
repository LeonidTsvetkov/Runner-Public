using UnityEngine;

namespace FPRunner
{
    public class RobotAnimController : MonoBehaviour
    {
        [SerializeField]
        private PhysicalMovement _movement;
        [SerializeField]
        private Transform _orientation;
        [Header("Wheels")]
        [SerializeField]
        private Transform[] _wheelBones;
        [SerializeField]
        private Vector3 _wheelRotationAxis;
        [SerializeField]
        private float _wheelRotationSpeed = 100f;

        private void Update()
        {
            RotateWheels();
        }

        private void RotateWheels()
        {
            for (int i = 0; i < _wheelBones.Length; i++)
            {
                _wheelBones[i].localRotation *= Quaternion.AngleAxis(_wheelRotationSpeed
                                                                     * _movement.CurrentVelocity.sqrMagnitude
                                                                     * Time.deltaTime
                                                                     * 1000f, _wheelRotationAxis);
            }
        }
    } 
}