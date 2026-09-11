
using UnityEngine;

public interface IDamageable {
    public void TakeDamage(int amount);
    public void TakeDamage(int amount, Vector2 enemyPosition);
}
