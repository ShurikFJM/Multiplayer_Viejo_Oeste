using UnityEngine;
using Unity.Netcode;


public class ConexionManager : MonoBehaviour
{

    public void Star_Host()
    {

        NetworkManager.Singleton.StartHost();

    }


    public void Start_Client()
    {

        NetworkManager.Singleton.StartClient();

    }   
    
    public void Star_Server()
    {

        NetworkManager.Singleton.StartServer();

    }    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
