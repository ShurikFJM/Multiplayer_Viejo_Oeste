using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
using Unity.Netcode;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class SplitScreenPlayerController : NetworkBehaviour
{
    [Header("Configuración de Movimiento")]
    [SerializeField] private float playerSpeed = 5.0f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravityValue = -9.81f;


    [Header("Configuración FPS")]
    public Transform playerCamera; 
    public float lookSensitivity = 150f;
    private float verticalRotation = 0f;
    private Vector3 velocity;
    public float gravity = -9.81f;


    [Header("Dash")]
    public float dashSpeed = 15f;
    public float dashTime = 0.2f;
    public float dashCooldown = 1f;
    private bool isDashing = false;
    private bool canDash = true;

    [Header("Combate y Munición")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public int maxAmmo = 10;
    public float reloadTime = 2f;

    [Header("Animaciones")]
    public Animator anim;

    [Header("UI del Jugador")]
    public TextMeshProUGUI ammoText;

    // Referencias de componentes
    private CharacterController controller;
    private PlayerInput playerInput;
    private Vector3 playerVelocity;
    private bool groundedPlayer;

    // Inputs
    private Vector2 moveInput;
    private bool jumpPressed;
    [HideInInspector] public Vector2 lookInput;

    // Variables internas de combate
    private int currentAmmo;
    private bool isReloading = false;
    private int myPlayerID;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();
    }

    private void Start()
    {
        // Obtenemos el ID del jugador y llenamos el cargador al iniciar
        myPlayerID = playerInput.playerIndex;
        currentAmmo = maxAmmo;
        UpdateAmmoUI();
    }

    // --- MÉTODOS DEL INPUT SYSTEM ---

    public void OnMove(InputValue value) { moveInput = value.Get<Vector2>(); }
    public void OnJump(InputValue value) { jumpPressed = value.isPressed; }
    public void OnLook(InputValue value) { lookInput = value.Get<Vector2>(); }

    public void OnShoot(InputValue value)
    {
        if (isReloading) return; // Si está recargando, ignorar el botón

        if (value.isPressed)
        {
            if (currentAmmo > 0)
            {
                Shoot();
            }
            else
            {
                // Si no hay balas, recargar automáticamente
                StartCoroutine(ReloadRoutine());
            }
        }
    }

    public void OnReload(InputValue value)
    {
        // 1. Esto nos dirá si Unity al menos está detectando que presionaste el botón
        Debug.Log("Se detectó el botón de recarga. isPressed: " + value.isPressed);

        if (value.isPressed)
        {
            // 2. Revisamos los candados lógicos
            if (isReloading)
            {
                Debug.Log("Cancelado: Ya estoy recargando.");
            }
            else if (currentAmmo == maxAmmo)
            {
                Debug.Log("Cancelado: El cargador ya está al máximo (" + currentAmmo + "). Tienes que disparar primero.");
            }
            else
            {
                // 3. Si pasa todos los filtros, recarga
                Debug.Log("¡Iniciando recarga manual!");
                StartCoroutine(ReloadRoutine());
            }
        }
    }

    // --- LÓGICA DE MOVIMIENTO ---

    void Update()
    {
        // --- 1. MIRAR (APUNTAR COMO FPS) ---
        // Rotar el cuerpo del jugador de izquierda a derecha
        float mouseX = lookInput.x * lookSensitivity * Time.deltaTime;
        transform.Rotate(Vector3.up * mouseX);

        // Rotar solo la cámara de arriba hacia abajo
        float mouseY = lookInput.y * lookSensitivity * Time.deltaTime;
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -90f, 90f); // Para no romperte el cuello

        if (playerCamera != null)
        {
            playerCamera.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
        }

        if (!IsOwner) return;

        // --- 2. MOVERSE (COMO FPS) ---
        // Ahora nos movemos hacia donde mira el cuerpo, no el mundo
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;

        // Gravedad
        if (controller.isGrounded)
        {
            velocity.y = -2f;
        }
        velocity.y += gravity * Time.deltaTime;

        // Aplicar el movimiento total
        controller.Move((move * playerSpeed * Time.deltaTime) + (velocity * Time.deltaTime));

        // --- 3. ANIMACIONES ---
        if (anim != null)
        {
            // Solo mandamos si nos estamos moviendo hacia adelante/atrás o a los lados
            anim.SetFloat("Speed", new Vector2(moveInput.x, moveInput.y).magnitude);
        }
    }

    // --- LÓGICA DE COMBATE ---

    private void Shoot()
    {
        currentAmmo--;
        UpdateAmmoUI();

        if (bulletPrefab != null && firePoint != null)
        {
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, transform.rotation);
            bullet.GetComponent<Bullet>().ownerID = myPlayerID;
        }
    }

    private IEnumerator ReloadRoutine()
    {
        isReloading = true;
        if (ammoText != null) ammoText.text = "Recargando...";

        // Esperamos el tiempo de recarga
        yield return new WaitForSeconds(reloadTime);

        // Llenamos el cargador y quitamos el candado
        currentAmmo = maxAmmo;
        isReloading = false;
        UpdateAmmoUI();
    }

    private void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text = currentAmmo + " / " + maxAmmo;
        }
    }
    public void OnDash(InputValue value)
    {
        // Solo podemos hacer dash si nos estamos moviendo y el cooldown terminó
        if (value.isPressed && canDash && moveInput != Vector2.zero)
        {
            StartCoroutine(DashRoutine());
        }
    }

    public void OnPause()
    {
        // Si el PauseManager existe en la escena, le decimos que cambie el estado de la pausa
        if (PauseManager.instance != null)
        {
            PauseManager.instance.TogglePause();
        }
    }

    private IEnumerator DashRoutine()
    {
        canDash = false;
        isDashing = true;

        // Guardamos la velocidad normal y aceleramos
        float originalSpeed = playerSpeed;
        playerSpeed = dashSpeed;

        // Esperamos una fracción de segundo (lo que dura el dash)
        yield return new WaitForSeconds(dashTime);

        // Volvemos a la normalidad
        playerSpeed = originalSpeed;
        isDashing = false;

        // Esperamos el tiempo de recarga antes de poder usarlo de nuevo
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
}