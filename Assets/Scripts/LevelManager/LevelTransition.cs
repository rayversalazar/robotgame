using Unity.VisualScripting;
using UnityEngine;

public class LevelTransition : MonoBehaviour
{
    [Header("Level Destination")]
    // This Enum creates the typo-free dropdown menu in the Unity Inspector
    [SerializeField] private SceneIndex destinationScene;
    [Header("Spawn Settings")]
    [Tooltip("The ID of the SpawnPoint in the next scene where the player should appear.")]
    [SerializeField] private string targetSpawnID;

    // This overrides the interaction method called when the player presses 'E'
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"Player entered door. Loading {destinationScene}...");

        // Calls the Singleton we just created to load the scene
        LevelManager.Instance.LoadScene(destinationScene,targetSpawnID);
    }
}
