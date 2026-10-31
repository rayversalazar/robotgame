using UnityEngine;
using Unity.Cinemachine; // Cinemachine 3.x namespace

public class DynamicCameraOffset : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CinemachineCamera vcam;
    [SerializeField] private Transform playerTransform;

    [Header("Height Bounds")]
    [Tooltip("The Y position in the world where offset reduction begins.")]
    [SerializeField] private float minY = 0f;
    [Tooltip("The Y position in the world where offset reaches its lowest point.")]
    [SerializeField] private float maxY = 20f;

    [Header("Camera Offset Bounds")]
    [Tooltip("Camera Y offset when player is at or below minY.")]
    [SerializeField] private float defaultOffsetY = 1.5f;
    [Tooltip("Camera Y offset when player reaches or exceeds maxY.")]
    [SerializeField] private float highOffsetY = -1.5f;

    private CinemachinePositionComposer positionComposer;

    private void Awake()
    {
        if (vcam == null) vcam = GetComponent<CinemachineCamera>();

        if (vcam != null)
        {
            // In Cinemachine 3, PositionComposer is a standard MonoBehaviour on the camera object
            positionComposer = vcam.GetComponent<CinemachinePositionComposer>();
        }
    }
    private void Start()
    {
        playerTransform = MainPlayer.Instance.transform;
    }

    private void Update()
    {
        if (positionComposer == null || playerTransform == null) return;

        // Calculate normalized height ratio between minY and maxY (clamped 0 to 1)
        float heightRatio = Mathf.InverseLerp(minY, maxY, playerTransform.position.y);

        // Smoothly interpolate the TargetOffset Y based on height
        Vector3 currentOffset = positionComposer.TargetOffset;
        currentOffset.y = Mathf.Lerp(defaultOffsetY, highOffsetY, heightRatio);
        positionComposer.TargetOffset = currentOffset;
    }
}