using UnityEngine;
using NeonStrike.Data;

namespace NeonStrike.Player
{
    public class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private Transform attackOrigin;
        [SerializeField] private LayerMask enemyLayers = ~0;
        [SerializeField] private float cooldown = 0.45f;
        private float nextAttack;

        private void Update()
        {
            if (Time.timeScale == 0f) return;
            if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.JoystickButton7)) && Time.time >= nextAttack)
                Attack();
        }

        public void Attack()
        {
            nextAttack = Time.time + cooldown;
            Vector3 origin = attackOrigin ? attackOrigin.position : transform.position + Vector3.up;
            Vector3 direction = transform.forward;
            float range = config ? config.attackRange : 2.4f;
            int damage = config ? config.playerDamage : 25;
            if (Physics.SphereCast(origin, 0.65f, direction, out RaycastHit hit, range, enemyLayers, QueryTriggerInteraction.Ignore))
            {
                PlayerHealth health = hit.collider.GetComponentInParent<PlayerHealth>();
                if (health && health.gameObject != gameObject) health.TakeDamage(damage);
            }
        }
    }
}
