using UnityEngine;
using System.IO;

public class SaveSystem
{
    private string savePath;

    public SaveSystem()
    {
        savePath = Path.Combine(Application.persistentDataPath, "save.json");
    }

    public void SaveGame(GameSaveData data)
    {
        var json = JsonUtility.ToJson(data);
        File.WriteAllText(savePath, json);
    }

    public GameSaveData LoadGame()
    {
        if (File.Exists(savePath))
        {
            var json = File.ReadAllText(savePath);
            return JsonUtility.FromJson<GameSaveData>(json);
        }

        return null;
    }
}
