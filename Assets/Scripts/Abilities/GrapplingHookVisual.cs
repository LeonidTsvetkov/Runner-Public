using System;
using UnityEngine;

namespace FPRunner
{
    public class GrapplingHookVisual : MonoBehaviour
    {
        public event Action Done;
        public event Action<float> RetractStart;

        [SerializeField]
        private LineRenderer _lineRenderer;

        [SerializeField]
        private GameObject _hookModelPrefab;

        [SerializeField]
        private float _hookSpeed = 20f;
        private float _retractSpeed;
        [SerializeField]
        private Vector3 _casterOffset;
        [SerializeField]
        private Vector3 _targetOffset;

        private Transform _hookFrom;
        private Transform _hookTarget;
        private Transform _hookModel;
        private Vector3 _hookTargetPosition;
        private Vector3 _hookPosition;
        private Vector3 _cachedTargetPosition;
        private float _totalRetractDistance;
        private float _currentProgress = 0f;
        private float _hookModelSpin;
        private bool _extending = false;
        private bool _retracting = false;

        private void Awake()
        {
            _hookModel = Instantiate(_hookModelPrefab).transform;
            //DontDestroyOnLoad(_hookModel.gameObject);
        }

        private void Start()
        {
            _lineRenderer.enabled = false;
            _hookModel.gameObject.SetActive(false);
        }

        public void Initialize(float playerMovementSpeed)
        {
            _retractSpeed = playerMovementSpeed;
        }

        public void FireHook(Transform from, Transform to)
        {
            _hookFrom = from;
            _hookTarget = to;
            _extending = true;
            _retracting = false;
            _currentProgress = 0f;
            _lineRenderer.enabled = true;
            _lineRenderer.positionCount = 2;

            _hookModel.gameObject.SetActive(true);
        }
        public void FireHook(Transform from, Vector3 position)
        {
            _hookFrom = from;
            _hookTargetPosition = position;
            _extending = true;
            _retracting = false;
            _currentProgress = 0f;
            _lineRenderer.enabled = true;
            _lineRenderer.positionCount = 2;

            _hookModel.gameObject.SetActive(true);
        }

        public void StopHook()
        {
            _extending = false;
            _retracting = false;
            _lineRenderer.enabled = false;
            _hookTarget = null;

            _hookModelSpin = 0f;
            _hookModel.gameObject.SetActive(false);

            Done?.Invoke();
        }

        private void Update()
        {
            if (!_extending && !_retracting) return;

            if (_extending)
            {
                if (_hookTarget != null)
                    _hookTargetPosition = _hookTarget.position + _targetOffset;

                _currentProgress += _hookSpeed * Time.deltaTime / Vector3.Distance(_hookFrom.position + _casterOffset, _hookTargetPosition);
                _currentProgress = Mathf.Clamp01(_currentProgress);

                _hookPosition = Vector3.Lerp(_hookFrom.position + _casterOffset, _hookTargetPosition, _currentProgress);

                if (_currentProgress >= 1f)
                {
                    StartRetracting();
                }
            }
            else if (_retracting)
            {
                _currentProgress -= _retractSpeed * Time.deltaTime / _totalRetractDistance;
                _currentProgress = Mathf.Clamp01(_currentProgress);

                _hookPosition = Vector3.Lerp(_hookFrom.position + _casterOffset, _cachedTargetPosition, _currentProgress);

                if (_currentProgress <= 0f)
                {
                    StopHook();

                    return;
                }
            }

            UpdateLineRenderer(_hookPosition);
            UpdateHookModel();
        }

        public void StartRetracting()
        {
            if (!_extending || _retracting)
                return;

            _extending = false;
            _retracting = true;
            _cachedTargetPosition = _hookPosition;
            _totalRetractDistance = Vector3.Distance(_cachedTargetPosition, _hookFrom.position + _casterOffset);

            RetractStart?.Invoke(_totalRetractDistance / _retractSpeed);
        }

        private void UpdateLineRenderer(Vector3 endPosition)
        {
            _lineRenderer.SetPosition(0, _hookFrom.position + _casterOffset);
            _lineRenderer.SetPosition(1, endPosition);
        }

        private void UpdateHookModel()
        {
            if (_extending)
            {
                _hookModelSpin += Time.deltaTime * 360f;
            }

            _hookModel.position = _hookPosition;
            _hookModel.rotation = Quaternion.LookRotation(
                (_hookPosition - _lineRenderer.GetPosition(0)).normalized)
                * Quaternion.Euler(0f, 0f, _hookModelSpin);
        }
    }
}