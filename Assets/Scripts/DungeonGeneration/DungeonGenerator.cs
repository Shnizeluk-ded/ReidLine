using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
public class DungeonGenerator : MonoBehaviour
{
    [Header("Конфигурация")]
    [SerializeField] private DungeonConfig config;
    public DungeonData CurrentData { get; private set; }
    private readonly Vector2Int[] dirs =
    {
new Vector2Int(0, 1),
new Vector2Int(1, 0),
new Vector2Int(0, -1),
new Vector2Int(-1, 0)
};
    private Dictionary<Vector2Int, Room> rooms = new Dictionary<Vector2Int, Room>();
    public Room StartRoom { get; private set; }
    public Room EndRoom { get; private set; }
    private void Start()
    {
        Generate();
    }
    public void Generate()
    {
        foreach (var room in rooms.Values)
        {
            if (room != null && room != StartRoom)
                Destroy(room.gameObject);
        }
        rooms.Clear();

        CurrentData = new DungeonData();

        StartRoom = GetComponent<Room>();
        Vector3 startPos = StartRoom.transform.position;

        RoomData startData = new RoomData(Vector2Int.zero, startPos, 0);
        CurrentData.rooms.Add(startData);
        CurrentData.startRoomGridPos = Vector2Int.zero;

        StartRoom.Initialize(startData);
        StartRoom.CloseAllDoors();
        rooms.Add(Vector2Int.zero, StartRoom);

        List<Vector2Int> cells = new List<Vector2Int> { Vector2Int.zero };
        while (cells.Count < config.maxRoomCount)
{
            Vector2Int current = cells[Random.Range(0, cells.Count)];
            Vector2Int next = current + dirs[Random.Range(0, 4)];
            if (!rooms.ContainsKey(next))
            {
                cells.Add(next);
                rooms.Add(next, null);
            }
        }
        foreach (var cell in cells)
        {
            if (cell == Vector2Int.zero) continue;

            Room prefab = config.roomPrefabs[Random.Range(0, config.roomPrefabs.Length)];
            Vector3 pos = startPos + new Vector3(cell.x * config.roomSize, 0, cell.y * config.roomSize);
            int dist = Mathf.Abs(cell.x) + Mathf.Abs(cell.y);

            RoomData roomData = new RoomData(cell, pos, dist);
            CurrentData.rooms.Add(roomData);

            Room room = Instantiate(prefab, pos, Quaternion.identity, transform);
            room.name = $"Room_{cell.x}_{cell.y}";
            room.Initialize(roomData);
            room.CloseAllDoors();

            rooms[cell] = room;
        }
        foreach (var pair in rooms)
        {
            Room room = pair.Value;
            Vector2Int pos = pair.Key;

            for (int i = 0; i < 4; i++)
            {
                Vector2Int neighborPos = pos + dirs[i];
                if (rooms.ContainsKey(neighborPos))
                {
                    room.SetDoor(i, true);
                }
            }
        }
        EndRoom = StartRoom;
        int maxDist = 0;
        foreach (var room in rooms.Values)
        {
            if (room.Distance == Mathf.Max(room.Distance, maxDist) && room.Distance != maxDist)
            {
                maxDist = room.Distance;
                EndRoom = room;
            }
        }
        CurrentData.endRoomGridPos = EndRoom.GridPos;
    }
}