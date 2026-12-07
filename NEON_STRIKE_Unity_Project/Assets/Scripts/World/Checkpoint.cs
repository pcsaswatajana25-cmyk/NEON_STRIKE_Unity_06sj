using UnityEngine;
using NeonStrike.Systems;

namespace NeonStrike.World
{
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField] private Transform respawnPoint;
        private bool activated;

        private void OnTriggerEnter(Collider other)
        {
            if (activated || !other.CompareTag("Player")) return;
            activated = true;
            if (GameManager.Instance) GameManager.Instance.SetCheckpoint(respawnPoint ? respawnPoint.position : transform.position);
        }
    }
}
