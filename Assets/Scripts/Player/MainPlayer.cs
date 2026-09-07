using Unity.VisualScripting;
using UnityEngine;

public class MainPlayer : MonoBehaviour
{
    [SerializeField] int maxHP;
    [SerializeField] int currentHP;
    [SerializeField] int attackDamage;

    void Start()
    {
        maxHP = currentHP;
    }

    void Update()
    {
        
    }
}
