using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RoomData
{
    public Vector2Int gridPos;
    public Vector3 worldPos;
    public int distance;

    public bool[] openWallDirs = new bool[4]; // NESW
    public bool isCleared;
    public List<Vector3> spawnedEnemyPositions = new List<Vector3>();

    public RoomData(Vector2Int gridPos, Vector3 worldPos, int distance)
    {
        this.gridPos = gridPos;
        this.worldPos = worldPos;
        this.distance = distance;
    }
}
