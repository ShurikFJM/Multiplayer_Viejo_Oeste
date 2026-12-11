using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public int damage = 25;
    [HideInInspector] public int ownerID; // El ID de quien disparó esto

    void Start()
    {
        // Destruimos la bala tras 3 segundos si no toca nada para no llenar la memoria
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        // La bala avanza hacia el frente
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        // 1. EL ESCUDO ANTI-SUELO: Si el objeto tiene la palabra "Floor" en su nombre, lo ignoramos y la bala sigue su camino.
        if (other.name.Contains("Floor"))
        {
            return;
        }

        // 2. EL CHIVATO: Nos dirá en la consola exactamente contra qué chocó
        Debug.Log("La bala chocó contra: " + other.name);

        PlayerHealth health = other.GetComponent<PlayerHealth>();
        DestructibleWall wall = other.GetComponent<DestructibleWall>();

        if (health != null && health.playerID != ownerID)
        {
            health.TakeDamage(damage, ownerID);
            Destroy(gameObject);
        }
        else if (wall != null)
        {
            wall.TakeDamage(1);
            Destroy(gameObject);
        }
        else if (health == null && wall == null)
        {
            Destroy(gameObject);
        }
    }
}