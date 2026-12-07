using UnityEngine;
using System;

namespace NeonStrike.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 100;
        public int CurrentHealth { get; private set; }
        public int MaxHealth => maxHealth;
        public event Action<int, int> HealthChanged;
        public event Action Died;

        private void Awake() { CurrentHealth = maxHealth; HealthChanged?.Invoke(CurrentHealth, maxHealth); }

        public void SetMaxHealth(int value, bool refill = true)
        {
            maxHealth = Mathf.Max(1, value);
            CurrentHealth = refill ? maxHealth : Mathf.Clamp(CurrentHealth, 0, maxHealth);
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        public void TakeDamage(int amount)
        {
            if (CurrentHealth <= 0) return;
            CurrentHealth = Mathf.Max(0, CurrentHealth - Mathf.Max(0, amount));
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
            if (CurrentHealth == 0) Died?.Invoke();
        }

        public void Heal(int amount)
        {
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + Mathf.Max(0, amount));
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }
    }
}
