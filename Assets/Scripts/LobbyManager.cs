using UnityEngine;
using Unity.Netcode;
using UnityEngine.SceneManagement; // Necesario para el LoadSceneMode

public class LobbyManager : NetworkBehaviour
{
    void Update()
    {
        // Regla de oro: Solo el Host puede cambiar la escena
        if (!IsServer) return;

        // Revisamos cuántos clientes (jugadores) están conectados a la red
        if (NetworkManager.Singleton.ConnectedClients.Count >= 2)
        {
            Debug.Log("¡Dos jugadores detectados! Viajando al duelo...");

            // Usamos el SceneManager de la RED, no el normal de Unity
            // IMPORTANTE: Escribe el nombre de tu escena exactamente igual, respetando mayúsculas
            NetworkManager.Singleton.SceneManager.LoadScene("EscenaDuelo", LoadSceneMode.Single);

            // Apagamos este script para que no intente cargar la escena 60 veces por segundo
            this.enabled = false;
        }
    }
}