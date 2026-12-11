using UnityEngine;

public class TopDownCamera : MonoBehaviour
{
    [Header("Configuración de la Cámara")]
    public Vector3 offset = new Vector3(0f, 10f, -8f);
    public float rotationSpeed = 150f; // Velocidad a la que gira la cámara

    private Transform target;
    private SplitScreenPlayerController playerController;
    private float currentYRotation = 0f;

    void Start()
    {
        if (transform.parent != null)
        {
            target = transform.parent;
            playerController = target.GetComponent<SplitScreenPlayerController>();

            // Desvinculamos la cámara
            transform.SetParent(null);
        }
    }

    void LateUpdate()
    {
        if (target != null && playerController != null)
        {
            // 1. Leemos el movimiento horizontal del mouse/joystick (eje X)
            float lookX = playerController.lookInput.x;

            // 2. Sumamos la rotación
            currentYRotation += lookX * rotationSpeed * Time.deltaTime;

            // 3. Calculamos el ángulo en formato Quaternion (rotando en el eje Y / Vertical)
            Quaternion rotation = Quaternion.Euler(0f, currentYRotation, 0f);

            // 4. Rotamos el 'offset' original por ese ángulo
            Vector3 rotatedOffset = rotation * offset;

            // 5. Posicionamos la cámara y hacemos que mire al jugador
            transform.position = target.position + rotatedOffset;
            transform.LookAt(target.position);
        }
    }
}