using UnityEngine;

public class PlayerUIConnector : MonoBehaviour
{
    [Header("UI Core Components")]
    public ScrapWallet scrapWallet;
    public GadgetEquipment gadgetEquipment;

    [Header("Body Part Routing")]
    public BodyPart headPart;
    public BodyPart chestPart;
    public BodyPart armPart;

    private void Start()
    {
        if (MainPlayer.Instance == null)
        {
            Debug.LogWarning("[PlayerUIConnector] Could not find MainPlayer.Instance!");
            return;
        }

        // 1. Hook initial references if MainPlayer doesn't have them yet
        if (MainPlayer.Instance.gadgetEquipment == null)
        {
            MainPlayer.Instance.scrapWallet = scrapWallet;
            MainPlayer.Instance.gadgetEquipment = gadgetEquipment;
        }
        else
        {
            // Player ALREADY has persistent equipment data—refresh visual equipment state
            MainPlayer.Instance.UpdateEquipmentVisuals();
        }

        // 2. Assign body parts on initial load
        if (MainPlayer.Instance.headPart == null)
        {
            MainPlayer.Instance.headPart = headPart;
            MainPlayer.Instance.chestPart = chestPart;
            MainPlayer.Instance.armPart = armPart;
        }

        Debug.Log("[PlayerUIConnector] Player successfully connected to UI.");
    }
}