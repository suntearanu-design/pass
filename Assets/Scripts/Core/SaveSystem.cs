using System;
using UnityEngine;

namespace MasakMasak.Core
{
    /// <summary>
    /// Sistem Save/Load berbasis PlayerPrefs dengan 3 slot penyimpanan.
    /// Dipakai bersama oleh Main Menu (Save/Load) dan Pause Menu di Gameplay.
    /// </summary>
    public static class SaveSystem
    {
        public const int SlotCount = 3;
        private const int MaxLevels = 5;
        private const string ActiveSlotKey = "Save_ActiveSlot";

        public struct SlotData
        {
            public bool HasData;
            public int Level;
            public int MaxUnlockedLevel;
            public int Coins;
            public int CustomersServed;
            public float RoundTimer;
            public string SavedAt;
        }

        public static bool HasPendingLoad { get; private set; }
        public static SlotData PendingLoadData { get; private set; }

        public static int ActiveSlot
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(ActiveSlotKey, 0), 0, SlotCount - 1);
            set
            {
                PlayerPrefs.SetInt(ActiveSlotKey, Mathf.Clamp(value, 0, SlotCount - 1));
                PlayerPrefs.Save();
            }
        }

        public static SlotData GetSlot(int slotIndex)
        {
            slotIndex = Mathf.Clamp(slotIndex, 0, SlotCount - 1);
            string prefix = $"SaveSlot_{slotIndex}_";

            bool hasData = PlayerPrefs.GetInt(prefix + "Exists", 0) == 1;
            if (!hasData)
            {
                return new SlotData { HasData = false, Level = 1, MaxUnlockedLevel = 1, Coins = 0, CustomersServed = 0, RoundTimer = 0f, SavedAt = "" };
            }

            return new SlotData
            {
                HasData = true,
                Level = Mathf.Clamp(PlayerPrefs.GetInt(prefix + "Level", 1), 1, MaxLevels),
                MaxUnlockedLevel = Mathf.Clamp(PlayerPrefs.GetInt(prefix + "MaxLevel", 1), 1, MaxLevels),
                Coins = Mathf.Max(0, PlayerPrefs.GetInt(prefix + "Coins", 0)),
                CustomersServed = Mathf.Max(0, PlayerPrefs.GetInt(prefix + "Served", 0)),
                RoundTimer = Mathf.Max(0f, PlayerPrefs.GetFloat(prefix + "Timer", 0f)),
                SavedAt = PlayerPrefs.GetString(prefix + "Time", "")
            };
        }

        public static void SaveToSlot(int slotIndex, int currentLevel, int coins, int customersServed = 0, float roundTimer = 0f)
        {
            slotIndex = Mathf.Clamp(slotIndex, 0, SlotCount - 1);
            string prefix = $"SaveSlot_{slotIndex}_";

            int maxUnlocked = GameScenes.MaxUnlockedLevel;
            int clampedLevel = Mathf.Clamp(currentLevel, 1, MaxLevels);
            string timestamp = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            PlayerPrefs.SetInt(prefix + "Exists", 1);
            PlayerPrefs.SetInt(prefix + "Level", clampedLevel);
            PlayerPrefs.SetInt(prefix + "MaxLevel", Mathf.Max(maxUnlocked, clampedLevel));
            PlayerPrefs.SetInt(prefix + "Coins", Mathf.Max(0, coins));
            PlayerPrefs.SetInt(prefix + "Served", Mathf.Max(0, customersServed));
            PlayerPrefs.SetFloat(prefix + "Timer", Mathf.Max(0f, roundTimer));
            PlayerPrefs.SetString(prefix + "Time", timestamp);

            for (int lv = 1; lv <= MaxLevels; lv++)
            {
                int completed = PlayerPrefs.GetInt("LevelCompleted_" + lv, 0);
                PlayerPrefs.SetInt(prefix + "Completed_" + lv, completed);
            }

            ActiveSlot = slotIndex;
            PlayerPrefs.Save();
        }

        public static bool LoadFromSlot(int slotIndex)
        {
            slotIndex = Mathf.Clamp(slotIndex, 0, SlotCount - 1);
            SlotData data = GetSlot(slotIndex);
            if (!data.HasData) return false;

            string prefix = $"SaveSlot_{slotIndex}_";

            for (int lv = 1; lv <= MaxLevels; lv++)
            {
                int completed = PlayerPrefs.GetInt(prefix + "Completed_" + lv, lv < data.MaxUnlockedLevel ? 1 : 0);
                PlayerPrefs.SetInt("LevelCompleted_" + lv, completed);
            }

            GameScenes.SelectedLevel = data.Level;
            ActiveSlot = slotIndex;
            HasPendingLoad = true;
            PendingLoadData = data;
            PlayerPrefs.Save();
            return true;
        }

        public static void ClearPendingLoad()
        {
            HasPendingLoad = false;
        }
    }
}
