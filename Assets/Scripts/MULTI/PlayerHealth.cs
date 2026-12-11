using UnityEngine;
using UnityEngine.InputSystem;
using TMPro; // Necesario para usar TextMeshPro

public class PlayerHealth : MonoBehaviour
{
    [Header("Estadísticas")]
    public int maxHealth = 100;
    private int currentHealth;
    private int myKills = 0; // Contador personal de bajas

    [HideInInspector] public int playerID;
    private CharacterController controller;

    [Header("Interfaz de Usuario (UI)")]
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI killsText;

    void Start()
    {
        currentHealth = maxHealth;
        controller = GetComponent<CharacterController>();
        playerID = GetComponent<PlayerInput>().playerIndex;

        // Nos registramos en el GameManager pasándole este script ("this")
        GameManager.instance.RegisterPlayer(playerID, this);

        // Actualizamos los textos al iniciar
        UpdateUI();
    }

    public void TakeDamage(int damage, int attackerID)
    {
        currentHealth -= damage;
        UpdateUI(); // Refresca la pantalla al recibir daño

        if (currentHealth <= 0)
        {
            Die(attackerID);
        }
    }

    // El GameManager llama a esto cuando matamos a alguien
    public void AddKill()
    {
        myKills++;
        UpdateUI(); // Refresca la pantalla al sumar una baja
    }

    void Die(int attackerID)
    {
        GameManager.instance.AddKill(attackerID);
        Respawn();
    }

    public void Respawn()
    {
        currentHealth = maxHealth;
        UpdateUI(); // Refresca la vida al revivir

        controller.enabled = false;
        transform.position = GameManager.instance.GetRandomSpawnPosition();
        controller.enabled = true;
    }

    // Función exclusiva para actualizar los textos
    void UpdateUI()
    {
        if (healthText != null) healthText.text = "HP: " + currentHealth;
        if (killsText != null) killsText.text = "Bajas: " + myKills;
    }

    public int GetKills()
    {
        return myKills;
    }
}