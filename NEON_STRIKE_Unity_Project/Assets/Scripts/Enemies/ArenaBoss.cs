using UnityEngine;
using NeonStrike.Player;

namespace NeonStrike.Enemies
{
    [RequireComponent(typeof(PlayerHealth))]
    public class ArenaBoss : MonoBehaviour
    {
        [SerializeField] private int bossHealth = 350;
        [SerializeField] private float enragedThreshold = 0.4f;
        [SerializeField] private float enragedSpeedMultiplier = 1.35f;
        private PlayerHealth health;
        private bool enraged;

        private void Awake()
        {
            health = GetComponent<PlayerHealth>();
            health.SetMaxHealth(bossHealth);
            health.HealthChanged += OnHealthChanged;
        }

        private void OnHealthChanged(int current, int max)
        {
            if (!enraged && current <= max * enragedThreshold)
            {
                enraged = true;
                EnemyAI ai = GetComponent<EnemyAI>();
                if (ai) ai.SetEnraged(enragedSpeedMultiplier);
                Debug.Log("OVERLORD ENRAGED!");
            }
        }

        private void OnDestroy()
        {
            if (health) health.HealthChanged -= OnHealthChanged;
        }
    }
}
