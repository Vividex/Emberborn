using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public sealed class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }
    public SaveData Data { get; private set; }

    private string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Data = LoadFromDisk() ?? new SaveData();
    }

    public void Save()
    {
        File.WriteAllText(SavePath, JsonUtility.ToJson(Data, true));
    }

    public void ClearSave()
    {
        Data = new SaveData();
        Save();
    }

    public void RecordCheckpoint(string scene, float x, float y)
    {
        Data.currentScene = scene;
        Data.spawnX = x;
        Data.spawnY = y;
        Save();
    }

    public bool IsFragmentCollected(string id)
    {
        return Data.collectedFragmentIds.Contains(id);
    }

    public void RecordFragmentCollected(string id)
    {
        if (!Data.collectedFragmentIds.Contains(id))
        {
            Data.collectedFragmentIds.Add(id);
            Save();
        }
    }

    public bool IsBarrierBurned(string id)
    {
        return Data.burnedBarrierIds.Contains(id);
    }

    public void RecordBarrierBurned(string id)
    {
        if (!Data.burnedBarrierIds.Contains(id))
        {
            Data.burnedBarrierIds.Add(id);
            Save();
        }
    }

    public void AddMoralScore(int delta)
    {
        Data.moralScore += delta;
    }

    private SaveData LoadFromDisk()
    {
        if (!File.Exists(SavePath))
        {
            return null;
        }

        try
        {
            return JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
        }
        catch
        {
            return null;
        }
    }
}

[Serializable]
public class SaveData
{
    public string currentScene = "AshenForest_Room1";
    public float spawnX = 2f;
    public float spawnY = 0.5f;
    public Milestone currentMilestone = Milestone.None;
    public int moralScore;
    public List<string> collectedFragmentIds = new();
    public List<string> burnedBarrierIds = new();
}
