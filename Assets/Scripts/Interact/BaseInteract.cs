using UnityEngine;

public abstract class BaseInteract : MonoBehaviour
{
    public virtual void InteractObject(MainPlayer player)
    {
        Debug.Log("Interacted!");
        Interaction(player);
    }
    protected abstract void Interaction(MainPlayer player);

}
