using System.Collections.Generic;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    public Room[] roomPrefabs;
    public float roomSize = 10f;
    public int roomCount = 10;

    //NESW
    Vector2Int[] dirs = {
        new Vector2Int(0, 1),
        new Vector2Int(1, 0),
        new Vector2Int(0, -1),
        new Vector2Int(-1, 0)
    };

    Dictionary<Vector2Int, Room> rooms = new Dictionary<Vector2Int, Room>();

    public Room StartRoom;
    public Room EndRoom;

    void Start()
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

        StartRoom = GetComponent<Room>();
        StartRoom.GridPos = Vector2Int.zero;
        StartRoom.CloseAllDoors();
        rooms.Add(Vector2Int.zero, StartRoom);

        List<Vector2Int> cells = new List<Vector2Int>();
        cells.Add(Vector2Int.zero);

        while (cells.Count < roomCount)
        {
            Vector2Int current = cells[Random.Range(0, cells.Count)];

            Vector2Int next = current + dirs[Random.Range(0, 4)];

            
            if (!rooms.ContainsKey(next))
            {
                cells.Add(next);
                rooms.Add(next, null); 
            }
        }

        Vector3 startPos = StartRoom.transform.position;

        foreach (var cell in cells)
        {
            if (cell == Vector2Int.zero) continue;

            Room prefab = roomPrefabs[Random.Range(0, roomPrefabs.Length)];
            Vector3 pos = startPos + new Vector3(cell.x * roomSize, 0, cell.y * roomSize);

            Room room = Instantiate(prefab, pos, Quaternion.identity, transform);
            room.GridPos = cell;
            room.CloseAllDoors();
            room.name = $"Room_{cell.x}_{cell.y}";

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
            int dist = Mathf.Abs(room.GridPos.x) + Mathf.Abs(room.GridPos.y); 

            if (dist > maxDist)
            {
                maxDist = dist;
                EndRoom = room;
            }
        }
    }
}