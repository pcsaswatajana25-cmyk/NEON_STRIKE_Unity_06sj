using UnityEngine;

namespace NeonStrike.Data
{
    [CreateAssetMenu(menuName = "NEON STRIKE/Game Config", fileName = "GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [Header("Player")]
        [Min(1)] public float moveSpeed = 7f;
        [Min(1)] public float sprintMultiplier = 1.35f;
        [Min(1)] public float jumpHeight = 1.7f;
        [Min(0)] public float gravity = 22f;
        [Min(1)] public float dashSpeed = 16f;
        [Min(0.1f)] public float dashDuration = 0.18f;
        [Min(0.1f)] public float dashCooldown = 1.1f;

        [Header("Combat")]
        [Min(1)] public int playerMaxHealth = 100;
        [Min(1)] public int playerDamage = 25;
        [Min(1)] public float attackRange = 2.4f;
        [Min(1)] public int enemyMaxHealth = 60;

        [Header("Progression")]
        [Min(1)] public int[] requiredCoresByLevel = { 5, 8, 10 };
        [Min(1)] public int[] enemyCountsByLevel = { 3, 5, 7 };
    }
}
