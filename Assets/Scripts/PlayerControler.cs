using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerControler : NetworkBehaviour
{
    [Header("UI Textos")]
    public TMP_Text textodebug;
    public TextMeshProUGUI textodebug2;

    [Header("Variables de Red")]
    public NetworkVariable<int> hp = new NetworkVariable<int>(100);

    public override void OnNetworkSpawn()
    {
        GameObject textoObj = GameObject.Find("Textodebug");
        if (textoObj != null)
        {
            textodebug = textoObj.GetComponent<TMP_Text>();
        }
        else
        {
            Debug.LogWarning("¡No encontré ningún objeto llamado 'Textodebug' en la escena!");
        }

        if (IsServer)
        {
            Debug.Log("Soy el server");
            hp.Value = 45; 
        }

        if (IsClient) Debug.Log("Soy el cliente");
        if (IsHost) Debug.Log("Soy el host");

    }

    void Update()
    {
        // Si no controlas a este objeto, VETE .l.
        if (!IsOwner) return;

        if (!IsOwner) return;

        // Si estamos en la escena de duelo, bloqueamos el movimiento
        if (SceneManager.GetActiveScene().name == "EscenaDuelo")
        {
            // Aquí podrías activar el cursor del ratón para elegir los botones
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return; // Salimos del Update antes de procesar el movimiento
        }

        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        float speed = 10f * Time.deltaTime;
        transform.Translate(new Vector3(x * speed, y * speed, 0));

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ShootServerRPC();
            ShootClientRPC();
        }
    }


    [Rpc(SendTo.ClientsAndHost)]
    public void ShootClientRPC()
    {
        if (textodebug != null)
        {
            textodebug.text = " (Mensaje Cliente)";
        }
    }

    [Rpc(SendTo.Server)]
    public void ShootServerRPC()
    {
        if (textodebug != null)
        {
            textodebug.text = "(Mensaje Servidor)";
        }
    }

    [Rpc(SendTo.Server)]
    public void ChangeHPRPC()
    {
        hp.Value = 45;
    }
}