using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [Header("Spawn Identifier")]
    [Tooltip("Must match the ID requested by the door you came from.")]
    public string spawnID;
}
