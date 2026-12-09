using UnityEngine;
using System.IO;

public class SaveSystem
{
    private string savePath;

    public SaveSystem()
    {
        savePath = Path.Combine(Application.persistentDataPath, "save.json");
    }

    public void SavePlayer(PlayerSaveData data)
    {
        var json = JsonUtility.ToJson(data);
        File.WriteAllText(savePath, json);
    }

    public PlayerSaveData LoadPlayer()
    {
        if (File.Exists(savePath))
        {
            var json = File.ReadAllText(savePath);
            return JsonUtility.FromJson<PlayerSaveData>(json);
        }

        return null;
    }
}
