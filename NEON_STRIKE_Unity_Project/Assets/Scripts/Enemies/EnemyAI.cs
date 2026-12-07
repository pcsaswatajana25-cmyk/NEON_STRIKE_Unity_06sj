using UnityEngine;
using UnityEngine.AI;
using NeonStrike.Data;
using NeonStrike.Player;

namespace NeonStrike.Enemies
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyAI : MonoBehaviour
    {
        public enum State { Patrol, Chase, Attack }
        [SerializeField] private EnemyProfile profile;
        [SerializeField] private Transform player;
        [SerializeField] private Transform[] patrolPoints;
        [SerializeField] private float repathInterval = 0.35f;

        private NavMeshAgent agent;
        private State state = State.Patrol;
        private int patrolIndex;
        private float nextRepath;
        private float nextAttack;
        private float speedMultiplier = 1f;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            if (!player)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p) player = p.transform;
            }
        }

        private void Start()
        {
            if (profile) agent.speed = profile.patrolSpeed;
            SetPatrolDestination();
        }

        private void Update()
        {
            if (!player || !agent.isOnNavMesh || Time.timeScale == 0f) return;
            float distance = Vector3.Distance(transform.position, player.position);
            float detect = profile ? profile.detectionRange : 10f;
            float attackRange = profile ? profile.attackRange : 1.8f;

            State desired = distance <= attackRange ? State.Attack :
                            distance <= detect ? State.Chase : State.Patrol;
            if (desired != state) EnterState(desired);

            if (state == State.Chase && Time.time >= nextRepath)
            {
                agent.SetDestination(player.position);
                nextRepath = Time.time + repathInterval;
            }
            else if (state == State.Patrol && !agent.pathPending && agent.remainingDistance <= 0.4f)
                SetPatrolDestination();

            if (state == State.Attack && Time.time >= nextAttack)
            {
                PlayerHealth health = player.GetComponent<PlayerHealth>();
                if (health) health.TakeDamage(profile ? profile.damage : 10);
                nextAttack = Time.time + (profile ? profile.attackCooldown : 1.2f);
            }
        }

        private void EnterState(State next)
        {
            state = next;
            if (state == State.Patrol)
            {
                agent.speed = (profile ? profile.patrolSpeed : 2f) * speedMultiplier;
                SetPatrolDestination();
            }
            else if (state == State.Chase)
                agent.speed = (profile ? profile.chaseSpeed : 4.5f) * speedMultiplier;
            else
                agent.ResetPath();
        }

        private void SetPatrolDestination()
        {
            if (!agent || !agent.isOnNavMesh) return;
            if (patrolPoints != null && patrolPoints.Length > 0 && patrolPoints[patrolIndex])
            {
                agent.SetDestination(patrolPoints[patrolIndex].position);
                patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
            }
            else
                agent.SetDestination(transform.position + new Vector3(Random.Range(-5f, 5f), 0f, Random.Range(-5f, 5f)));
        }

        public void SetTarget(Transform target) => player = target;
        public void SetEnraged(float multiplier) { speedMultiplier = Mathf.Max(1f, multiplier); if (state == State.Chase) agent.speed = (profile ? profile.chaseSpeed : 4.5f) * speedMultiplier; }
    }
}
