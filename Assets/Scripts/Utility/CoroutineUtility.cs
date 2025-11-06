using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FPRunner.Utility
{
    [DisallowMultipleComponent]
    public class CoroutineUtility : Singleton<CoroutineUtility>
    {
        private Coroutine coroutine;
        private readonly Queue<Action> m_Callbacks = new Queue<Action>();
        private readonly List<Action> m_TempCallbacks = new List<Action>();

        /// <summary>
        /// Will execute callback at the end of the current frame;<br></br>
        /// <i>Note:</i> callbacks are added to a queue and then executed one at a time at the end of the frame.
        /// </summary>
        /// <param name="callback"></param>
        public void CallAtEndOfFrame(Action callback)
        {
            m_Callbacks.Enqueue(callback);
            coroutine ??= StartCoroutine(CallAtEndOfFrameCoroutine());
        }

        /* public static void AddToListAtEndOfFrame<T>(List<T> list, T element, Action<T> callback = null)
         {
             CallAtEndOfFrame(() => AddAndCallback(list, element, callback));
         }
         public static void RemoveFromListAtEndOfFrame<T>(List<T> list, T element, Action<T> callback = null)
         {
             CallAtEndOfFrame(() => RemoveAndCallback(list, element, callback));
         }

         private static void AddAndCallback<T>(List<T> list, T element, Action<T> callback)
         {
             list.Add(element);
             callback?.Invoke(element);
         }
         private static void RemoveAndCallback<T>(List<T> list, T element, Action<T> callback)
         {
             list.Add(element);
             callback?.Invoke(element);
         }*/

        // Coroutine to execute a callback at the end of the frame
        private IEnumerator CallAtEndOfFrameCoroutine()
        {
            yield return new WaitForEndOfFrame();
            while (m_Callbacks.Count > 0)
            {
                m_TempCallbacks.Add(m_Callbacks.Dequeue());
            }
            foreach (Action callback in m_TempCallbacks)
            {
                callback.Invoke();
            }
            m_TempCallbacks.Clear();
            coroutine = null;
        }
    }
}