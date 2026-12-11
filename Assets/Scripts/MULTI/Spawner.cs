using UnityEngine;
using UnityEngine.InputSystem;

public class Spawner : MonoBehaviour
{

    public Transform[] spawnPos;
    int spawnCount = 0;
    public void OnplayerJoined(PlayerInput playerInput)
    {

        playerInput.transform.position = spawnPos[spawnCount].position;
        spawnCount++;

    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
