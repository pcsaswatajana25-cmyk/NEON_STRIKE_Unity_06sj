using UnityEngine;
using NeonStrike.Systems;

namespace NeonStrike.World
{
    public class Collectible : MonoBehaviour
    {
        [SerializeField] private int value = 1;
        [SerializeField] private float spinSpeed = 90f;
        private void Update() => transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            if (GameManager.Instance) GameManager.Instance.AddCores(value);
            gameObject.SetActive(false);
        }
    }
}
