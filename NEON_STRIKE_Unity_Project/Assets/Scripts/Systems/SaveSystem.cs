using System;
using System.IO;
using UnityEngine;

namespace NeonStrike.Systems
{
    [Serializable]
    public class SaveData
    {
        public int highestUnlockedLevel = 1;
        public int highScore = 0;
        public int totalCores = 0;
        public float musicVolume = 0.7f;
        public float sfxVolume = 0.8f;
        public float sensitivity = 2.2f;
    }

    public static class SaveSystem
    {
        private static string SavePath => Path.Combine(Application.persistentDataPath, "neon_strike_save.json");
        public static SaveData Load()
        {
            try
            {
                if (!File.Exists(SavePath)) return new SaveData();
                SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
                return data ?? new SaveData();
            }
            catch (Exception e) { Debug.LogWarning($"Save load failed: {e.Message}"); return new SaveData(); }
        }

        public static void Save(SaveData data)
        {
            try
            {
                string json = JsonUtility.ToJson(data, true);
                string temp = SavePath + ".tmp";
                File.WriteAllText(temp, json);
                if (File.Exists(SavePath)) File.Delete(SavePath);
                File.Move(temp, SavePath);
            }
            catch (Exception e) { Debug.LogError($"Save failed: {e.Message}"); }
        }
    }
}
