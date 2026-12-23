using UnityEngine;

public class GameSaveManager : MonoBehaviour
{
    [SerializeField] private Player[] players;
    [SerializeField] private ContainerSaveManager containerManager;

    private SaveSystem saveSystem;

    private void Awake()
    {
        saveSystem = new SaveSystem();
    }
    private void Start()
    {
        if (!RunManager.Instance.IsNewRun())
            LoadGame();
    }


    public void SaveGame()
    {
        GameSaveData saveData = new GameSaveData();

        foreach (Player player in players)
            saveData.SetPlayer(player.GetSaveData());

        saveData.containers = containerManager.GetSaveData();

        saveSystem.SaveGame(saveData);
    }

    public void LoadGame()
    {
        GameSaveData saveData = saveSystem.LoadGame();

        if (saveData == null) return;

        foreach (Player player in players)
        {
            player.LoadFromSave(saveData.GetPlayer(player.PlayerId));
        }

        containerManager.LoadFromSave(saveData.containers);
    }
}
