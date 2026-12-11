using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public CinemachineBrain brain;

    public CinemachineCamera cam1, cam2;

    void Start()
    {


        cam1 = GetComponent<CinemachineCamera>();
        cam2 = GetComponent<CinemachineCamera>();

            brain.SetCameraOverride(1, 1, cam1, cam2, 1, 0);
    }
     void Update()
    {
        
    }
}
