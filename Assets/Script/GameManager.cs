using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;


[CreateAssetMenu(fileName = "GameData", menuName = "Game/GameData")]

public class GameManager : ScriptableObject
{
    public enum Mode
    {
        None,
        Nomal,
        Hard
    }

    [Header("ゲーム情報")]
    public Mode mode;
    public bool pause;
    public bool gameOver;

    [Header("ゲームデータ")]
    public int point;
    public int maxPoint;
    public float sumPoint;
    public float gamePlay;

    //-------------------------------------------------------------------------------------------------------------------------------------------------------

    private static string SavePath => Path.Combine(Application.persistentDataPath, "GameData.json");
    public void Save()
    {
        string json = JsonUtility.ToJson(this);
        File.WriteAllText(SavePath, json);
        Debug.Log($"GameDataを保存しました: {SavePath}");
    }

    public void Load()
    {
        if (File.Exists(SavePath))
        {
            string json = File.ReadAllText(SavePath);
            JsonUtility.FromJsonOverwrite(json, this);
            Debug.Log("GameDataを読み込みました");
        }
        else
        {
            Debug.LogWarning("セーブデータが見つかりませんでした");
        }
    }

    public void ResetData()
    {
        point = maxPoint = 0;
        sumPoint = gamePlay = 0;
        Save();
    }
}
