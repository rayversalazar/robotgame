using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Ensure this order exactly matches your File > Build Settings list!
public enum SceneIndex
{
    Level_01 = 0,
    Level_02 = 1,
}

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Call this from your doors/portals just like before
    public void LoadScene(SceneIndex sceneToLoad)
    {
        // We cast the Enum directly to an integer. This creates ZERO memory garbage.
        StartCoroutine(LoadSceneAsyncCoroutine((int)sceneToLoad));
    }

    private IEnumerator LoadSceneAsyncCoroutine(int buildIndex)
    {
        // 1. (Optional) Play a fade-to-black animation here and "yield return new WaitForSeconds(1f);"

        // 2. Begin loading the scene in the background without freezing the game
        AsyncOperation operation = SceneManager.LoadSceneAsync(buildIndex);

        // 3. Keep the coroutine running until Unity finishes loading the scene
        while (!operation.isDone)
        {
            // You can access operation.progress here to update a UI Loading Bar (goes from 0 to 0.9)
            // float progress = Mathf.Clamp01(operation.progress / 0.9f);

            yield return null; // Wait for the next frame
        }

        // 4. (Optional) Play a fade-in animation here once the scene is ready
    }

    public void RestartCurrentScene()
    {
        StartCoroutine(LoadSceneAsyncCoroutine(SceneManager.GetActiveScene().buildIndex));
    }
}