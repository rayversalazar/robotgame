using UnityEngine;

public class Interact : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject floatingText;
    void Start()
    {
        floatingText.SetActive(false); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null) { floatingText.SetActive(true); }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision != null) { floatingText.SetActive(false); }
    }

    public void InteractObject()
    {
        Debug.Log("Interacted!");
    }
}
