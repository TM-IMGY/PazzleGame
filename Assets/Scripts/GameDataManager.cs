using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;


public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance { get; private set; }

    public PlayerData CurrentPlayerData { get; private set; }

    [System.Serializable]
    public class PieceInstanceData { public int id; }

    [System.Serializable]
    public class BackgroundInstanceData { public int id; }

    [System.Serializable]
    public class PlayerData
    {
        public List<int> scoreRanking = new List<int> { 0, 0, 0, 0, 0 };
        public int coin = 0;

        public List<PieceInstanceData> ownedPieces = new();
        public int[] selectedPieceIDs = Enumerable.Repeat(-1, 9).ToArray();

        public List<BackgroundInstanceData> ownedBackground = new();
        public int selectedBackgroundID = 0;

        // 初期アイテム
        public PlayerData()
        {
            for (int i = 0; i < 9; i++) ownedPieces.Add(new PieceInstanceData { id = i });
            for (int i = 0; i < 9; i++) selectedPieceIDs[i] = i;

            ownedBackground.Add(new BackgroundInstanceData { id = 0 });
            selectedBackgroundID = 0;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        CurrentPlayerData = SaveManager.Load();
        if (CurrentPlayerData == null)
        {
            CurrentPlayerData = new PlayerData();
        }
    }

    public void Save()
    {
        SaveManager.Save(CurrentPlayerData);
    }

    public static class SaveManager
    {
        private static string SaveKey = "PlayerData";

        public static void Save(PlayerData data)
        {
            if (data.selectedPieceIDs == null || data.selectedPieceIDs.Length != 9)
            {
                data.selectedPieceIDs = Enumerable.Repeat(-1, 9).ToArray();
            }

            string json = JsonUtility.ToJson(data);
            PlayerPrefs.SetString(SaveKey, json);
            PlayerPrefs.Save();
        }

        public static PlayerData Load()
        {
            if (PlayerPrefs.HasKey(SaveKey))
            {
                string json = PlayerPrefs.GetString(SaveKey);
                return JsonUtility.FromJson<PlayerData>(json);
            }
            return null;
        }
    }

    public static class PlayerDataValidator
    {
        public static bool HasEnoughPieces(GameDataManager.PlayerData data)
        {
            return data.selectedPieceIDs != null && data.selectedPieceIDs.Length == 9 && data.selectedPieceIDs.All(id => id != -1);
        }
    }

    [ContextMenu("データ初期化")]
    public void ResetPlayerData()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("PlayerDataを初期化しました");
    }

}
