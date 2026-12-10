using UnityEngine;

public class ContainerSaveManager : MonoBehaviour
{
    [SerializeField] private LootContainer[] containers;
    [SerializeField] private ItemDatabase database;

    private SaveSystem saveSystem;
    private bool isLoading;

    private void Awake()
    {
        saveSystem = new SaveSystem();
    }

    private void Start()
    {
        if (RunManager.Instance.IsNewRun())
        {
            ResetSavedContainers();
            return;
        }

        GameSaveData saveData = saveSystem.LoadGame();

        if (saveData != null)
            LoadFromSave(saveData.containers);

    }

    private void OnEnable()
    {
        foreach (var container in containers)
        {
            container.GetInventory().OnInventoryChanged += SaveContainers;
        }
    }

    private void OnDisable()
    {
        foreach (var container in containers)
        {
            container.GetInventory().OnInventoryChanged -= SaveContainers;
        }
    }

    public ContainerSaveData[] GetSaveData()
    {
        ContainerSaveData[] saveData = new ContainerSaveData[containers.Length];

        for (int i = 0; i < containers.Length; i++)
        {
            saveData[i] = containers[i].GetSaveData();
        }

        return saveData;
    }

    public void LoadFromSave(ContainerSaveData[] saveData)
    {
        if (saveData == null) return;
        isLoading = true;

        foreach (var container in containers)
        {
            foreach (var savedContainer in saveData)
            {
                if (container.GetContainerId() == savedContainer.containerId)
                {
                    container.LoadFromSave(savedContainer, database);
                    break;
                }
            }
        }
        isLoading = false;
    }

    public void SaveContainers()
    {
        if (isLoading) return;
        GameSaveData gameSaveData = saveSystem.LoadGame();

        if (gameSaveData == null)
            gameSaveData = new GameSaveData();

        gameSaveData.containers = GetSaveData();

        saveSystem.SaveGame(gameSaveData);
    }

    public void ResetSavedContainers()
    {
        GameSaveData saveData = saveSystem.LoadGame();

        if (saveData == null)
            saveData = new GameSaveData();

        saveData.containers = new ContainerSaveData[0];

        saveSystem.SaveGame(saveData);
    }
}
