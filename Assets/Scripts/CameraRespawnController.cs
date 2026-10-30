using System.Collections;
using Unity.Cinemachine; // Cinemachine 3.x
using UnityEngine;

public class CameraRespawnController : MonoBehaviour
{
    public static CameraRespawnController Instance { get; private set; }

    [Header("Camera References")]
    [SerializeField] private CinemachineCamera virtualCamera;
    [SerializeField] private Camera mainCamera;

    [Header("Timing")]
    [SerializeField] private float preSpawnDelay = 0.5f; // Duration camera sits at spawn point BEFORE player appears

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        AutoDetectCamera();
    }

    public void AutoDetectCamera()
    {
        if (virtualCamera == null)
            virtualCamera = FindAnyObjectByType<CinemachineCamera>();

        if (mainCamera == null)
            mainCamera = Camera.main != null ? Camera.main : FindAnyObjectByType<Camera>();
    }

    public IEnumerator RespawnSequence(MainPlayer player, Vector2 spawnPosition)
    {
        AutoDetectCamera();

        Vector3 oldPlayerPos = player.transform.position;
        Vector3 newPlayerPos = spawnPosition;
        Vector3 warpDelta = newPlayerPos - oldPlayerPos;

        // 1. Hide player renderers immediately so they vanish from the death spot
        SetPlayerRenderersVisible(player, false);

        // 2. Move player transform under the hood so Cinemachine target math remains valid
        player.physics.ResetMomentum();
        player.transform.position = spawnPosition;
        if (player.physics.rb != null) player.physics.rb.position = spawnPosition;

        // 3. Teleport camera directly to respawn location
        float currentZ = mainCamera != null ? mainCamera.transform.position.z : -10f;
        Vector3 targetCameraPos = new Vector3(spawnPosition.x, spawnPosition.y, currentZ);

        if (mainCamera != null) mainCamera.transform.position = targetCameraPos;

        if (virtualCamera != null)
        {
            virtualCamera.transform.position = targetCameraPos;
            virtualCamera.OnTargetObjectWarped(player.transform, warpDelta);
            virtualCamera.PreviousStateIsValid = false;
        }

        // 4. CAMERA SITS AT SPAWN POINT FIRST (Player remains invisible)
        if (preSpawnDelay > 0f)
        {
            yield return new WaitForSecondsRealtime(preSpawnDelay);
        }

        // 5. SPAWN PLAYER (Make visible and trigger spawn state)
        SetPlayerRenderersVisible(player, true);
        player.RespawnAt(spawnPosition);
    }

    private void SetPlayerRenderersVisible(MainPlayer player, bool isVisible)
    {
        SpriteRenderer[] renderers = player.GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer sr in renderers)
        {
            sr.enabled = isVisible;
        }
    }
}