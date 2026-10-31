using UnityEngine;
using Unity.Cinemachine; // Use Cinemachine if on older Unity versions

public class CameraPlayerBinder : MonoBehaviour
{
    private void Start()
    {
        BindToPlayer();
    }

    public void BindToPlayer()
    {
        if (MainPlayer.Instance == null) return;

        // Handles Cinemachine v3 (Unity 6)
        var cinemachineCam = GetComponent<CinemachineCamera>();
        if (cinemachineCam != null)
        {
            cinemachineCam.Follow = MainPlayer.Instance.transform;
            return;
        }
    }
}