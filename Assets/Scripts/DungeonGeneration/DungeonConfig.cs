using UnityEngine;

[CreateAssetMenu(fileName = "DungeonConfig", menuName = "Scriptable Objects/DungeonConfig")]
public class DungeonConfig : ScriptableObject
{
    public Room[] roomPrefabs;
    public float roomSize = 10f;
    public int maxRoomCount = 10;
}
