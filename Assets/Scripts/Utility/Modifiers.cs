using System;
using System.Collections.Generic;
using UnityEngine;

namespace FPRunner
{
    public enum ModifierType
    {
        /// <summary>
        /// The modifier will be multiplied by this amount.<br></br>
        /// <i>Note:</i> if multiple <b>Multiply</b> modifiers are active, they will all be applied.
        /// </summary>
        Multiply,
        /// <summary>
        /// The modifier will be set to this value.<br></br>
        /// <i>Note:</i> if multiple <b>Set</b> modifiers are active, only the last one will be applied (the last one that was added).
        /// </summary>
        Set
    }

    [Serializable]
    public class Modifier
    {
        public ModifierType type { get; private set; }
        public float value { get; private set; }

        [Obsolete]
        public void SetValue(float value)
        {
            this.value = value;
        }

        public Modifier(ModifierType type, float value)
        {
            this.type = type;
            this.value = value;
        }
    }

    public class Modifiers
    {
        [SerializeField] private readonly List<Modifier> modifiers = new List<Modifier>();

        public event Action ModifierChanged;

        public float CurrentModifier { get; private set; } = 1F;

        public Modifiers()
        {
            CalculateModifier();
        }
        public Modifiers(List<Modifier> modifiers)
        {
            this.modifiers = modifiers;
            CalculateModifier();
        }

        public Modifier AddModifier(ModifierType modifierType, float value)
        {
            Modifier modifier = new Modifier(modifierType, value);

            AddModifier(modifier);

            return modifier;
        }

        public void SetModifierValue(Modifier modifier, float value)
        {
            if (modifiers.Contains(modifier))
            {
#pragma warning disable CS0612 // Type or member is obsolete
                modifier.SetValue(value);
#pragma warning restore CS0612 // Type or member is obsolete
                CalculateModifier();
            }
        }

        public void AddModifier(Modifier modifier)
        {
            modifiers.Add(modifier);
            CalculateModifier();
            ModifierChanged?.Invoke();
        }

        public bool RemoveModifier(Modifier modifier)
        {
            if (modifiers.Remove(modifier))
            {
                CalculateModifier();
                ModifierChanged?.Invoke();
                return true;
            }
            return false;
        }

        public void ClearModifiers()
        {
            modifiers.Clear();
            CurrentModifier = 1F;
            ModifierChanged?.Invoke();
        }

        public void CalculateModifier()
        {
            float result = 1F;

            for (int i = modifiers.Count - 1; i >= 0; i--)
            {
                if (modifiers[i].type == ModifierType.Multiply)
                    result *= modifiers[i].value;
                else
                {
                    CurrentModifier = modifiers[i].value;
                    return;
                }
            }

            CurrentModifier = result;
        }
    }
}