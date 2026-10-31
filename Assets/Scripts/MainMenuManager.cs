using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    public void PlayGame()
    {
        // Pass the exact string ID to the LevelManager
        LevelManager.Instance.LoadScene(SceneIndex.Level_01, "gameStart");
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game Triggered");
        Application.Quit();
    }
}