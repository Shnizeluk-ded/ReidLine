using UnityEngine;

[CreateAssetMenu(fileName = "RoomConfig", menuName = "Scriptable Objects/RoomConfig")]
public class RoomConfig : ScriptableObject
{
    public bool isStartRoom;
    public int maxEnemies = 5;
    public GameObject[] enemyPrefabs;
}
