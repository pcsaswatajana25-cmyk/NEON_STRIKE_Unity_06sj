using UnityEngine;
using UnityEngine.SceneManagement;
using NeonStrike.Systems;

namespace NeonStrike.World
{
    public class LevelExit : MonoBehaviour
    {
        [SerializeField] private int requiredCores = 5;
        [SerializeField] private string nextScene;
        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player") || !GameManager.Instance) return;
            if (GameManager.Instance.CoresThisLevel < requiredCores) return;
            GameManager.Instance.CompleteLevel();
            if (!string.IsNullOrEmpty(nextScene)) SceneManager.LoadScene(nextScene);
            else GameManager.Instance.ShowVictory();
        }
    }
}
