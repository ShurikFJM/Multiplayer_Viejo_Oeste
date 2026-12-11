using UnityEngine;

public class DestructibleWall : MonoBehaviour
{
    public int health = 3; // Cuántas balas aguanta

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            // Opcional: Aquí podrías instanciar un sistema de partículas de explosión
            Destroy(gameObject);
        }
    }
}