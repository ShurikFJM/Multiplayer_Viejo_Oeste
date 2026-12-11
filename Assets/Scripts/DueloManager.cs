using UnityEngine;
using Unity.Netcode;
using TMPro;

public class DueloManager : NetworkBehaviour
{
    public enum Accion { Ninguna, Recargar, Disparar, Proteger }

    [Header("UI Textos")]
    public TMP_Text infoTexto;
    public TMP_Text balasHostTexto;
    public TMP_Text balasClientTexto;
    public TMP_Text scoreHostTexto;
    public TMP_Text scoreClientTexto;

    [Header("Sonidos")]
    public AudioSource audioSource;
    public AudioClip sonidoDisparo;
    public AudioClip sonidoRecargar;
    public AudioClip sonidoBloqueo;

    [Header("Posiciones")]
    public Transform posicionHost;
    public Transform posicionCliente;

    // Variables de red para Balas (Max 1) y Puntaje
    public NetworkVariable<int> balasHost = new NetworkVariable<int>(0);
    public NetworkVariable<int> balasClient = new NetworkVariable<int>(0);
    public NetworkVariable<int> scoreHost = new NetworkVariable<int>(0);
    public NetworkVariable<int> scoreClient = new NetworkVariable<int>(0);

    private Accion eleccionHost = Accion.Ninguna;
    private Accion eleccionClient = Accion.Ninguna;

    public override void OnNetworkSpawn()
    {
        // Actualizar UI cuando cambien los valores
        balasHost.OnValueChanged += (oldV, newV) => balasHostTexto.text = "Bala: " + (newV > 0 ? "SI" : "NO");
        balasClient.OnValueChanged += (oldV, newV) => balasClientTexto.text = "Bala: " + (newV > 0 ? "SI" : "NO");
        scoreHost.OnValueChanged += (oldV, newV) => scoreHostTexto.text = "P1: " + newV;
        scoreClient.OnValueChanged += (oldV, newV) => scoreClientTexto.text = "P2: " + newV;

        AcomodarJugadores();
    }

    private void AcomodarJugadores()
    {
        if (NetworkManager.Singleton.LocalClient != null && NetworkManager.Singleton.LocalClient.PlayerObject != null)
        {
            Transform miSoldado = NetworkManager.Singleton.LocalClient.PlayerObject.transform;
            if (IsHost) { miSoldado.position = posicionHost.position; miSoldado.rotation = posicionHost.rotation; }
            else { miSoldado.position = posicionCliente.position; miSoldado.rotation = posicionCliente.rotation; }
        }
    }

    public void BotonElegirAccion(int indiceAccion)
    {
        Accion elegida = (Accion)indiceAccion;
        // Solo enviamos si tenemos balas para disparar
        if (elegida == Accion.Disparar && (IsHost ? balasHost.Value == 0 : balasClient.Value == 0)) return;

        EnviarEleccionRpc(elegida);
    }

    [Rpc(SendTo.Server, RequireOwnership = false)]
    public void EnviarEleccionRpc(Accion elegida, RpcParams rpcParams = default)
    {
        ulong idEnviado = rpcParams.Receive.SenderClientId;
        if (idEnviado == NetworkManager.ServerClientId) eleccionHost = elegida;
        else eleccionClient = elegida;

        if (eleccionHost != Accion.Ninguna && eleccionClient != Accion.Ninguna) ResolverDuelo();
    }

    private void ResolverDuelo()
    {
        // Lógica de Balas (Máximo 1)
        if (eleccionHost == Accion.Recargar && balasHost.Value < 1) balasHost.Value = 1;
        if (eleccionClient == Accion.Recargar && balasClient.Value < 1) balasClient.Value = 1;
        if (eleccionHost == Accion.Disparar) balasHost.Value = 0;
        if (eleccionClient == Accion.Disparar) balasClient.Value = 0;

        // Determinar Sonidos y Resultados
        bool disparoEfectuado = (eleccionHost == Accion.Disparar || eleccionClient == Accion.Disparar);
        bool huboBloqueo = (eleccionHost == Accion.Proteger && eleccionClient == Accion.Disparar) ||
                           (eleccionClient == Accion.Proteger && eleccionHost == Accion.Disparar);

        // Procesar Muertes y Puntos
        bool hostMuere = (eleccionClient == Accion.Disparar && eleccionHost != Accion.Proteger);
        bool clientMuere = (eleccionHost == Accion.Disparar && eleccionClient != Accion.Proteger);

        string msg = "Siguiente turno...";
        if (hostMuere && clientMuere) msg = "¡Empate!";
        else if (hostMuere) { scoreClient.Value++; msg = "¡P2 Anota!"; }
        else if (clientMuere) { scoreHost.Value++; msg = "¡P1 Anota!"; }

        // Enviar sonidos y texto a todos
        ReproducirSonidosYTextoRpc(msg, eleccionHost, eleccionClient);

        eleccionHost = Accion.Ninguna;
        eleccionClient = Accion.Ninguna;
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void ReproducirSonidosYTextoRpc(string msg, Accion actH, Accion actC)
    {
        infoTexto.text = msg;

        // Prioridad de sonidos: Bloqueo > Disparo > Recarga
        if ((actH == Accion.Disparar && actC == Accion.Proteger) || (actC == Accion.Disparar && actH == Accion.Proteger))
            audioSource.PlayOneShot(sonidoBloqueo);
        else if (actH == Accion.Disparar || actC == Accion.Disparar)
            audioSource.PlayOneShot(sonidoDisparo);
        else if (actH == Accion.Recargar || actC == Accion.Recargar)
            audioSource.PlayOneShot(sonidoRecargar);
    }
}