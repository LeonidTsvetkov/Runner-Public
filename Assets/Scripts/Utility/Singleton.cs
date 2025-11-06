/**
 * Singleton.cs
 * Author: Luke Holland (http://lukeholland.me/)
 */

using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
	private static T _instance;
	private static readonly object _instanceLock = new object();
	private static bool _quitting = false;

	public static T Instance
	{
		get
		{
            lock (_instanceLock)
			{
				if (_instance == null && !_quitting)
				{
					_instance = FindFirstObjectByType<T>();
					if (_instance == null)
					{
						GameObject go = new GameObject(typeof(T).ToString());
						_instance = go.AddComponent<T>();

						DontDestroyOnLoad(_instance.gameObject);
					}
				}

				return _instance;
			}
		}
	}

	protected virtual void Awake()
	{
		if (_instance == null)
		{
			_instance = gameObject.GetComponent<T>();
			DontDestroyOnLoad(gameObject);
		}
		else if (_instance.GetInstanceID() != GetInstanceID())
		{
			Destroy(gameObject);
            Debug.LogWarning(string.Format("Instance of {0} already exists, removing {1}", GetType().FullName, ToString()));
		}
	}

    protected virtual void OnApplicationQuit() => _quitting = true;
}
public class SingletonNonPersistent<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;
    private static readonly object _instanceLock = new object();
    private static bool _quitting = false;

    public static T Instance
    {
        get
        {
            lock (_instanceLock)
            {
                if (_instance == null && !_quitting)
                {
                    _instance = FindFirstObjectByType<T>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject(typeof(T).ToString());
                        _instance = go.AddComponent<T>();
                    }
                }

                return _instance;
            }
        }
    }

    protected virtual void Awake()
    {
        if (_instance == null)
        {
            _instance = gameObject.GetComponent<T>();
        }
        else if (_instance.GetInstanceID() != GetInstanceID())
        {
            Destroy(gameObject);
            Debug.LogWarning(string.Format("Instance of {0} already exists, removing {1}", GetType().FullName, ToString()));
        }
    }

    protected virtual void OnApplicationQuit() => _quitting = true;
}
public class NetworkSingleton<T> : NetworkBehaviour where T : NetworkBehaviour
{
    private static T _instance;
    private static readonly object _instanceLock = new object();
    private static bool _quitting = false;

    public static T Instance
    {
        get
        {
            lock (_instanceLock)
            {
                if (_instance == null && !_quitting)
                {
                    _instance = FindFirstObjectByType<T>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject(typeof(T).ToString());
                        _instance = go.AddComponent<T>();

                        DontDestroyOnLoad(_instance.gameObject);
                    }
                }

                return _instance;
            }
        }
    }

    protected virtual void Awake()
    {
        if (_instance == null)
        {
            _instance = gameObject.GetComponent<T>();
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance.GetInstanceID() != GetInstanceID())
        {
            Destroy(gameObject);
            Debug.LogWarning(string.Format("Instance of {0} already exists, removing {1}", GetType().FullName, ToString()));
        }
    }

    protected virtual void OnApplicationQuit() => _quitting = true;
}
public class NetworkSingletonNonPersistent<T> : NetworkBehaviour where T : NetworkBehaviour
{
    private static T _instance;
    private static readonly object _instanceLock = new object();
    private static bool _quitting = false;

    public static T Instance
    {
        get
        {
            lock (_instanceLock)
            {
                if (_instance == null && !_quitting)
                {
                    _instance = FindFirstObjectByType<T>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject(typeof(T).ToString());
                        _instance = go.AddComponent<T>();
                    }
                }

                return _instance;
            }
        }
    }

    protected virtual void Awake()
    {
        if (_instance == null)
        {
            _instance = gameObject.GetComponent<T>();
        }
        else if (_instance.GetInstanceID() != GetInstanceID())
        {
            Destroy(gameObject);
            Debug.LogWarning(string.Format("Instance of {0} already exists, removing {1}", GetType().FullName, ToString()));
        }
    }

    protected virtual void OnApplicationQuit() => _quitting = true;
}