using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para reiniciar el nivel
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Configuración de Partida")]
    public int killsToWin = 5;
    public Transform[] spawnPoints;

    private Dictionary<int, PlayerHealth> activePlayers = new Dictionary<int, PlayerHealth>();
    private bool gameEnded = false;

    void Awake()
    {
        instance = this;
    }

    public void RegisterPlayer(int playerID, PlayerHealth playerScript)
    {
        if (!activePlayers.ContainsKey(playerID))
        {
            activePlayers.Add(playerID, playerScript);
        }
    }

    public void AddKill(int shooterID)
    {
        if (gameEnded) return; // Si ya acabó, ignorar más bajas

        if (activePlayers.ContainsKey(shooterID))
        {
            activePlayers[shooterID].AddKill();

            // Comprobamos si este jugador acaba de ganar
            if (activePlayers[shooterID].GetKills() >= killsToWin)
            {
                EndGame(shooterID);
            }
        }
    }

    public Vector3 GetRandomSpawnPosition()
    {
        if (spawnPoints.Length == 0) return Vector3.up * 2f; // Si no hay puntos, aparece en el centro pero a 2 metros de altura

        int randomIndex = Random.Range(0, spawnPoints.Length);

        // Tomamos la posición original del punto y le SUMAMOS 2 metros en el eje Y
        return spawnPoints[randomIndex].position + new Vector3(0f, 2f, 0f);
    }

    private void EndGame(int winnerID)
    {
        gameEnded = true;
        Debug.Log("¡EL JUGADOR " + winnerID + " HA GANADO LA PARTIDA!");

        // Ralentizamos el tiempo para un efecto dramático de final de partida
        Time.timeScale = 0.3f;

        // Invocamos el reinicio de la escena después de 2 segundos (tiempo real)
        Invoke("RestartMatch", 2f);
    }

    private void RestartMatch()
    {
        // Devolvemos el tiempo a la normalidad
        Time.timeScale = 1f;
        // Recargamos la escena actual para generar un nuevo mapa procedural
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}