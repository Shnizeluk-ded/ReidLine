using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DungeonData
{
    public Vector2Int startRoomGridPos;
    public Vector2Int endRoomGridPos;
    public List<RoomData> rooms = new List<RoomData>();

    public RoomData GetRoomData(Vector2Int gridPos)
    {
        return rooms.Find(r => r.gridPos == gridPos);
    }
}
