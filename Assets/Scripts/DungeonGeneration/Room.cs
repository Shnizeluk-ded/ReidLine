using UnityEngine;

public class Room : MonoBehaviour
{
    [Header("Конфигурация")]
    [SerializeField] private RoomConfig config;

    [Header("Стены и двери (NESW)")]
    [SerializeField] private GameObject[] closedWalls;
    [SerializeField] private GameObject[] openWalls;
    [SerializeField] private GameObject[] doors;

    [Header("Точки спавна")]
    [SerializeField] private Transform[] spawnPoints;

    public RoomData Data { get; private set; }

    public Vector2Int GridPos
    {
        get => Data != null ? Data.gridPos : Vector2Int.zero;
        set { if (Data != null) Data.gridPos = value; }
    }

    public int Distance
    {
        get => Data != null ? Data.distance : 0;
        set { if (Data != null) Data.distance = value; }
    }

    private int aliveEnemies;

    public void Initialize(RoomData data)
    {
        Data = data;
        OpenDoors();
    }

    public void SetDoor(int dir, bool open)
    {
        if (dir < 0 || dir >= 4) return;

        if (Data != null)
            Data.openWallDirs[dir] = open;

        closedWalls[dir].SetActive(!open);
        openWalls[dir].SetActive(open);
    }

    public void CloseAllDoors()
    {
        for (int i = 0; i < 4; i++)
            SetDoor(i, false);
    }

    private void PlayerEnter()
    {
        if (Data == null || Data.isCleared) return;

        CloseDoors();

        aliveEnemies = 0;
        Data.spawnedEnemyPositions.Clear();

        int maxAllowed = config != null ? config.maxEnemies : spawnPoints.Length;

        foreach (Transform sp in spawnPoints)
        {
            if (aliveEnemies >= maxAllowed) break;
            if (sp == null) continue;

            GameObject prefabToSpawn = GetRandomEnemyPrefab();
            if (prefabToSpawn == null)
            {
                break;
            }

            GameObject enemy = Instantiate(prefabToSpawn, sp.position, sp.rotation, transform);
            aliveEnemies++;
            Data.spawnedEnemyPositions.Add(enemy.transform.position);
        }

        if (aliveEnemies == 0)
        {
            Data.isCleared = true;
            OpenDoors();
        }
    }

    private GameObject GetRandomEnemyPrefab()
    {
        if (config != null && config.enemyPrefabs != null && config.enemyPrefabs.Length > 0)
        {
            int index = Random.Range(0, config.enemyPrefabs.Length);
            return config.enemyPrefabs[index];
        }
        return null;
    }

    public void EnemyDied()
    {
        aliveEnemies--;

        if (aliveEnemies <= 0)
        {
            aliveEnemies = 0;
            if (Data != null)
                Data.isCleared = true;
            OpenDoors();
        }
    }

    private void CloseDoors()
    {
        foreach (var door in doors)
            door.SetActive(true);
    }

    private void OpenDoors()
    {
        foreach (var door in doors)
            door.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bool isStart = config != null && config.isStartRoom;
            if (!isStart)
                PlayerEnter();
        }
    }
}
