//using System.Collections;
//using UnityEngine;

//public class GlassCrack : MonoBehaviour
//{
//    [SerializeField] private GameObject _root;
//    [SerializeField] private Transform _explosionTransform;
//    [SerializeField] private Rigidbody[] _shards;
//    [SerializeField] private float _power;
//    [SerializeField] private float _radius;
//    [SerializeField] private float _upwards;


//    public void Start()
//    {
//        StartCoroutine(DelayStart());
//    }

//    private IEnumerator DelayStart()
//    {
//        yield return new WaitForSeconds(3f);
//        ExplosionShards();
//    }
//    public void ExplosionShards()
//    {
//        _root.SetActive(false);
//        for (int i = 0; i < _shards.Length; ++i)
//        {
//            _shards[i].gameObject.SetActive(true);
//            _shards[i].AddExplosionForce(_power, _explosionTransform.position, _radius, _upwards);

//        }
//    }
//}

//-----------------------------------------------------------------------------------------------------------------------------------------------//

//using System.Collections;
//using UnityEngine;

//public class GlassCrack : MonoBehaviour
//{
//    [SerializeField] private GameObject _root;
//    [SerializeField] private Transform _explosionTransform;
//    [SerializeField] private Rigidbody[] _shards;
//    [SerializeField] private float _power;
//    [SerializeField] private float _radius;
//    [SerializeField] private float _upwards;

//    private Vector3[] _initialPositions; // Массив для хранения начальных позиций осколков
//    private Quaternion[] _initialRotations; // Массив для хранения начальных вращений осколков

//    public void Start()
//    {
//        // Сохраняем начальные позиции и вращения осколков
//        if (_shards != null && _shards.Length > 0)
//        {
//            _initialPositions = new Vector3[_shards.Length];
//            _initialRotations = new Quaternion[_shards.Length];

//            for (int i = 0; i < _shards.Length; ++i)
//            {
//                _initialPositions[i] = _shards[i].transform.position;
//                _initialRotations[i] = _shards[i].transform.rotation;
//            }
//        }
//    }

//    private void Update()
//    {
//        // Проверяем, была ли нажата клавиша F
//        if (Input.GetKeyDown(KeyCode.F))
//        {
//            ExplosionShards();
//        }
//    }

//    public void ExplosionShards()
//    {
//        if (_root != null)
//        {
//            _root.SetActive(false); // Отключаем корневой объект
//        }

//        if (_shards != null && _shards.Length > 0)
//        {
//            for (int i = 0; i < _shards.Length; ++i)
//            {
//                if (_shards[i] != null)
//                {
//                    _shards[i].gameObject.SetActive(true); // Активируем каждый осколок
//                    _shards[i].AddExplosionForce(_power, _explosionTransform.position, _radius, _upwards);
//                }
//            }
//        }

//        // Запускаем корутину для восстановления состояния через 3 секунды
//        StartCoroutine(RestoreStateAfterDelay(3f));
//    }

//    private IEnumerator RestoreStateAfterDelay(float delay)
//    {
//        yield return new WaitForSeconds(delay);

//        if (_root != null)
//        {
//            _root.SetActive(true); // Включаем корневой объект обратно
//        }

//        if (_shards != null && _shards.Length > 0)
//        {
//            for (int i = 0; i < _shards.Length; ++i)
//            {
//                if (_shards[i] != null)
//                {
//                    _shards[i].linearVelocity = Vector3.zero; // Останавливаем движение осколков
//                    _shards[i].angularVelocity = Vector3.zero; // Останавливаем вращение осколков
//                    _shards[i].transform.position = _initialPositions[i]; // Возвращаем к начальной позиции
//                    _shards[i].transform.rotation = _initialRotations[i]; // Возвращаем к начальному вращению
//                    _shards[i].gameObject.SetActive(false); // Деактивируем осколки
//                }
//            }
//        }
//    }
//}

//-----------------------------------------------------------------------------------------------------------------------------------------------//

using System.Collections;
using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
    public class GlassCrack : NetworkBehaviour, IInteractable
    {
        [SerializeField] private GameObject _root; // Корневой объект (цельный меш)
        [SerializeField] private Transform _explosionTransform; // Точка взрыва
        [SerializeField] private Rigidbody[] _shards; // Массив осколков
        [SerializeField] private float _power = 100f; // Сила взрыва
        [SerializeField] private float _radius = 5f; // Радиус взрыва
        [SerializeField] private float _upwards = 2f; // Коэффициент вертикальной силы
        [SerializeField] private float _duration = 3f;
        [SerializeField] private Color colorBad = Color.red;

        private bool _enabled = true;

        private Vector3[] _initialPositions; // Начальные позиции осколков
        private Quaternion[] _initialRotations; // Начальные вращения осколков
        private Material _rootMaterial; // Материал корневого объекта
        private MeshCollider meshCollider;
        private Color colorGoodForeground;
        private Color colorGoodBackground;

        private void Start()
        {
            meshCollider = _root.GetComponent<MeshCollider>();
            // Сохраняем начальные позиции и вращения осколков
            if (_shards != null && _shards.Length > 0)
            {
                _initialPositions = new Vector3[_shards.Length];
                _initialRotations = new Quaternion[_shards.Length];

                for (int i = 0; i < _shards.Length; ++i)
                {
                    _initialPositions[i] = _shards[i].transform.position;
                    _initialRotations[i] = _shards[i].transform.rotation;
                }
            }

            // Получаем материал корневого объекта
            if (_root != null && _root.TryGetComponent(out Renderer renderer))
            {
                _rootMaterial = renderer.material;
                colorGoodForeground = renderer.material.GetColor("_ForegroundColor");
                colorGoodBackground = renderer.material.GetColor("_BackgroundColor");
            }
        }

        private void EnableCollider()
        {
            // Включаем коллизию
            if (meshCollider != null)
            {
                meshCollider.enabled = true;
            }
        }

        private void DisableCollider()
        {
            // Выключаем коллизию
            if (meshCollider != null)
            {
                meshCollider.enabled = false;
            }
        }

        //private void Update()
        //{
        //    // Проверяем, была ли нажата клавиша F
        //    if (Input.GetKeyDown(KeyCode.F))
        //    {
        //        ExplosionShards();
        //    }
        //}

        [Rpc(SendTo.NotMe)]
        public void ExplosionShardsRpc()
        {
            ExplosionShards();
        }
        public void ExplosionShards()
        {
            if (!_enabled)
                return;

            _enabled = false;

            DisableCollider();
            if (_root != null)
            {
                _root.SetActive(false); // Отключаем корневой объект
            }

            if (_shards != null && _shards.Length > 0)
            {
                for (int i = 0; i < _shards.Length; ++i)
                {
                    if (_shards[i] != null)
                    {
                        _shards[i].gameObject.SetActive(true); // Активируем каждый осколок
                        _shards[i].AddExplosionForce(_power, _explosionTransform.position, _radius, _upwards);
                    }
                }
            }

            // Запускаем корутину для восстановления состояния через 3 секунды
            if (_root != null)
            {
                _root.SetActive(true); // Включаем корневой объект обратно

                // Запускаем корутину для плавного изменения альфы материала
                if (_rootMaterial != null)
                {
                    StartCoroutine(FadeInMaterial(_rootMaterial, _duration, 0.85f));
                }
            }
            StartCoroutine(RestoreStateAfterDelay(_duration));
        }

        private IEnumerator RestoreStateAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (_shards != null && _shards.Length > 0)
            {
                for (int i = 0; i < _shards.Length; ++i)
                {
                    if (_shards[i] != null)
                    {
                        _shards[i].linearVelocity = Vector3.zero; // Останавливаем движение осколков
                        _shards[i].angularVelocity = Vector3.zero; // Останавливаем вращение осколков
                        _shards[i].transform.position = _initialPositions[i]; // Возвращаем к начальной позиции
                        _shards[i].transform.rotation = _initialRotations[i]; // Возвращаем к начальному вращению
                        _shards[i].gameObject.SetActive(false); // Деактивируем осколки
                    }
                }
            }
        }

        private IEnumerator FadeInMaterial(Material material, float duration, float targetAlpha)
        {
            float startTime = Time.time;
            float startAlpha = 0;
            float alphaDelta = targetAlpha - startAlpha;

            material.SetColor("_ForegroundColor", colorBad);
            material.SetColor("_BackgroundColor", colorBad);

            while (Time.time - startTime < duration)
            {
                float t = (Time.time - startTime) / duration; // Прогресс времени от 0 до 1
                float currentAlpha = Mathf.Lerp(startAlpha, targetAlpha, t); // Линейная интерполяция альфы
                material.SetFloat("_Alpha", currentAlpha); // Устанавливаем новое значение альфы
                yield return null; // Ждём следующий кадр
            }

            // Убеждаемся, что альфа достигла целевого значения
            EnableCollider();

            _enabled = true;

            material.SetFloat("_Alpha", targetAlpha);
            material.SetColor("_ForegroundColor", colorGoodForeground);
            material.SetColor("_BackgroundColor", colorGoodBackground);
        }

        public void OnInteract(GameObject interactor)
        {
            ExplosionShards();
            ExplosionShardsRpc();
        }
    } 
}