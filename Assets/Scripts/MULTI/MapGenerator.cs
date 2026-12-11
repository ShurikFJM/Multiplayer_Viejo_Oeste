using UnityEngine;
using System.Collections.Generic;

public class MapGenerator : MonoBehaviour
{
    [Header("Tamaño del Mapa")]
    public int width = 20;
    public int height = 20;

    [Header("Prefabs")]
    public GameObject floorPrefab;
    public GameObject wallPrefab;     
    public GameObject obstaclePrefab; 

    [Header("Configuración")]
    [Range(0f, 1f)]
    public float obstacleProbability = 0.25f; 

    private void Awake()
    {
        // Generamos el mapa en el Awake, justo antes de que los jugadores puedan unirse
        GenerateMap();
    }

    void GenerateMap()
    {
        List<Transform> mapSpawnPoints = new List<Transform>();

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                // Posición actual en la cuadrícula
                Vector3 pos = new Vector3(x, 0, z);

                // 1. Siempre ponemos un suelo en la posición (x, 0, z)
                Instantiate(floorPrefab, pos, Quaternion.Euler(90f, 0f, 0f), transform);


                // Elevamos la posición Y a 0.5f para que las paredes queden sobre el suelo
                Vector3 itemPos = new Vector3(x, 0.5f, z);

                // 2. Definimos las "Zonas Seguras" (Esquinas de 4x4 bloques)
                bool isSafeZone = (x < 4 && z < 4) || (x > width - 5 && z < 4) ||
                                  (x < 4 && z > height - 5) || (x > width - 5 && z > height - 5);

                // 3. Lógica de colocación
                if (x == 0 || x == width - 1 || z == 0 || z == height - 1)
                {
                    // Estamos en el borde: Ponemos un muro indestructible
                    Instantiate(wallPrefab, itemPos, Quaternion.identity, transform);
                }
                else if (isSafeZone)
                {
                    // Estamos en una esquina segura. 
                    // Elegimos un bloque específico de esta zona para que sea el Spawn Point exacto
                    if ((x == 2 && z == 2) || (x == width - 3 && z == 2) ||
                        (x == 2 && z == height - 3) || (x == width - 3 && z == height - 3))
                    {
                        GameObject spawnObj = new GameObject($"Spawn_{x}_{z}");
                        spawnObj.transform.position = itemPos;
                        spawnObj.transform.SetParent(transform);
                        mapSpawnPoints.Add(spawnObj.transform);
                    }
                }
                else
                {
                    // TRUCO DE DISEÑO: Solo permitimos obstáculos en coordenadas donde 'x' y 'z' sean pares.
                    // Esto garantiza que todas las líneas impares (1, 3, 5...) sean siempre pasillos libres.
                    bool isSpacedOut = (x % 2 == 0) && (z % 2 == 0);

                    if (isSpacedOut && Random.value < obstacleProbability)
                    {
                        Instantiate(obstaclePrefab, itemPos, Quaternion.identity, transform);
                    }
                }
            }
        }

        // 4. Conectamos los Spawns generados con el GameManager
        if (GameManager.instance != null)
        {
            GameManager.instance.spawnPoints = mapSpawnPoints.ToArray();
        }
    }
}