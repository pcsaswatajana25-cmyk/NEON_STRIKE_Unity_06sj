using UnityEngine;
using UnityEngine.SceneManagement;
using NeonStrike.Data;
using NeonStrike.Player;

namespace NeonStrike.Systems
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        [SerializeField] private GameConfig config;
        public int CoresThisLevel { get; private set; }
        public int Score { get; private set; }
        public int CurrentLevel => Mathf.Clamp(SceneManager.GetActiveScene().buildIndex + 1, 1, 3);
        public Vector3 CheckpointPosition { get; private set; }
        public SaveData SaveData { get; private set; }

        public System.Action<int> CoresChanged;
        public System.Action<int> ScoreChanged;

        private void Awake()
        {
            if (Instance && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
            SaveData = SaveSystem.Load();
        }

        private void Start()
        {
            PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();
            if (playerHealth && config) playerHealth.SetMaxHealth(config.playerMaxHealth);
            CheckpointPosition = Vector3.zero;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { CoresThisLevel = 0; CoresChanged?.Invoke(CoresThisLevel); CheckpointPosition = Vector3.zero; }

        public void AddCores(int amount)
        {
            CoresThisLevel += amount;
            Score += amount * 100;
            SaveData.totalCores += amount;
            CoresChanged?.Invoke(CoresThisLevel);
            ScoreChanged?.Invoke(Score);
            SaveData.highScore = Mathf.Max(SaveData.highScore, Score);
            SaveSystem.Save(SaveData);
        }

        public void SetCheckpoint(Vector3 position)
        {
            CheckpointPosition = position;
            SaveSystem.Save(SaveData);
        }

        public void CompleteLevel()
        {
            SaveData.highestUnlockedLevel = Mathf.Max(SaveData.highestUnlockedLevel, CurrentLevel + 1);
            SaveData.highScore = Mathf.Max(SaveData.highScore, Score);
            SaveSystem.Save(SaveData);
        }

        public void ShowVictory() => Debug.Log($"NEON STRIKE complete! Score: {Score}");

        public void ResetLevelProgress()
        {
            CoresThisLevel = 0;
            CoresChanged?.Invoke(CoresThisLevel);
        }

        public void Pause(bool paused) => Time.timeScale = paused ? 0f : 1f;

        public void ReturnToCheckpoint()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player)
            {
                Vector3 target = CheckpointPosition == Vector3.zero ? Vector3.zero : CheckpointPosition;
                CharacterController cc = player.GetComponent<CharacterController>();
                if (cc) cc.enabled = false;
                player.transform.position = target;
                if (cc) cc.enabled = true;
                PlayerHealth health = player.GetComponent<PlayerHealth>();
                if (health) health.Heal(health.MaxHealth);
            }
        }

        private void OnDestroy() { if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded; }
        private void OnApplicationPause(bool pause) { if (pause && SaveData != null) SaveSystem.Save(SaveData); }
        private void OnApplicationQuit() { if (SaveData != null) SaveSystem.Save(SaveData); }
    }
}
