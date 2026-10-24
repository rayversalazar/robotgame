using UnityEngine;

public class PlayerUIConnector : MonoBehaviour
{
    [Header("UI Core Components")]
    public ScrapWallet scrapWallet;
    public GadgetEquipment gadgetEquipment;

    [Header("Body Part Routing")]
    public BodyPart headPart;
    public BodyPart chestPart;
    public BodyPart armPart; // Represents the shared UI health pool for both arms

    private void Start()
    {
        if (MainPlayer.Instance != null)
        {
            // Inject the UI economy and equipment into the player
            MainPlayer.Instance.scrapWallet = scrapWallet;
            MainPlayer.Instance.gadgetEquipment = gadgetEquipment;

            // Connect the physical Body Parts directly to the player
            MainPlayer.Instance.headPart = headPart;
            MainPlayer.Instance.chestPart = chestPart;
            MainPlayer.Instance.armPart = armPart;

            Debug.Log("Player successfully connected to ScrapSystem UI and Body Parts.");
        }
        else
        {
            Debug.LogWarning("PlayerUIConnector could not find MainPlayer.Instance!");
        }
    }
}