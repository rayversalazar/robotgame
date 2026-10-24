using UnityEngine;

public class TestPanel : MonoBehaviour
{
    [SerializeField] private ScrapWallet wallet;
    [SerializeField] private BodyPart head;

    [SerializeField] private BodyPart chest;
    [SerializeField] private BodyPart arm;
    [SerializeField] private GadgetInventory inventory;
    [SerializeField] private GadgetData[] testGadgets;

    private int nextGadgetIndex = 0;

    [SerializeField] private int scrapAmount = 25;
    [SerializeField] private int damageAmount = 2;

    public void AddScrap()
    {
        wallet.Add(scrapAmount);
    }

    public void DamageAll()
    {
        head.TakeDamage(damageAmount);
        chest.TakeDamage(damageAmount);
        arm.TakeDamage(damageAmount);
    }

    public void AddNextGadget()
    {
        if (testGadgets == null || testGadgets.Length == 0)
        {
            Debug.LogWarning("TestPanel: no test gadgets assigned.");
            return;
        }

        GadgetData gadget = testGadgets[nextGadgetIndex];
        bool added = inventory.TryAdd(gadget);

        Debug.Log(added ? "Added " + gadget.DisplayName : "Inventory full.");

        nextGadgetIndex = (nextGadgetIndex + 1) % testGadgets.Length;
    }


}
