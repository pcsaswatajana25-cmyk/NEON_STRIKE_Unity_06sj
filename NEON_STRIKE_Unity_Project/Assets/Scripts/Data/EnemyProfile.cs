using UnityEngine;

namespace NeonStrike.Data
{
    [CreateAssetMenu(menuName = "NEON STRIKE/Enemy Profile", fileName = "EnemyProfile")]
    public class EnemyProfile : ScriptableObject
    {
        public float patrolSpeed = 2f;
        public float chaseSpeed = 4.5f;
        public float detectionRange = 10f;
        public float attackRange = 1.8f;
        public float attackCooldown = 1.2f;
        public int damage = 10;
        public int maxHealth = 60;
    }
}
