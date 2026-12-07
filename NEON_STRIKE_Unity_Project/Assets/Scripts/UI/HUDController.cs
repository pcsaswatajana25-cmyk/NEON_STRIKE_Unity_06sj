using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NeonStrike.Player;
using NeonStrike.Systems;

namespace NeonStrike.UI
{
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private TMP_Text coresText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private PlayerHealth playerHealth;

        private void Start()
        {
            if (!playerHealth)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p) playerHealth = p.GetComponent<PlayerHealth>();
            }
            if (playerHealth) playerHealth.HealthChanged += UpdateHealth;
            if (GameManager.Instance)
            {
                GameManager.Instance.CoresChanged += UpdateCores;
                GameManager.Instance.ScoreChanged += UpdateScore;
                UpdateCores(GameManager.Instance.CoresThisLevel);
                UpdateScore(GameManager.Instance.Score);
            }
            UpdateHealth(playerHealth ? playerHealth.CurrentHealth : 100, playerHealth ? playerHealth.MaxHealth : 100);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                TogglePause();
        }

        public void TogglePause()
        {
            bool paused = Time.timeScale > 0f;
            if (GameManager.Instance) GameManager.Instance.Pause(paused);
            if (pausePanel) pausePanel.SetActive(paused);
        }

        public void Resume()
        {
            if (GameManager.Instance) GameManager.Instance.Pause(false);
            if (pausePanel) pausePanel.SetActive(false);
        }

        private void UpdateHealth(int current, int max) { if (healthText) healthText.text = $"HP {current}/{max}"; }
        private void UpdateCores(int value) { if (coresText) coresText.text = $"CORES {value}"; }
        private void UpdateScore(int value) { if (scoreText) scoreText.text = $"SCORE {value}"; }

        private void OnDestroy()
        {
            if (playerHealth) playerHealth.HealthChanged -= UpdateHealth;
            if (GameManager.Instance)
            {
                GameManager.Instance.CoresChanged -= UpdateCores;
                GameManager.Instance.ScoreChanged -= UpdateScore;
            }
        }
    }
}
