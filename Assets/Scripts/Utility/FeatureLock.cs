using System;

namespace FPRunner
{
    public class FeatureLock
    {
        public event Action Locked;
        public event Action Unlocked;

        private int m_Locks = 0;

        public bool IsLocked { get; private set; } = false;

        /// <summary>
        /// 
        /// </summary>
        /// <returns>True if was locked just now.<br></br>
        /// False if was already locked before.</returns>
        public bool Lock()
        {
            m_Locks++;

            if (m_Locks == 1)
            {
                IsLocked = true;
                Locked?.Invoke();
                return true;
            }
            return false;
        }
        /// <summary>
        ///
        /// </summary>
        /// <returns>True if was unlocked just now.<br></br>
        /// False if was unlocked before or if still locked.</returns>
        public bool Unlock()
        {
            if (m_Locks > 0)
            {
                m_Locks--;

                if (m_Locks == 0)
                {
                    IsLocked = false;
                    Unlocked?.Invoke();
                    return true;
                }
            }
            return false;
        }
    }
}