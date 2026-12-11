using UnityEngine;

public class TurnManager : MonoBehaviour
{
    // Definimos las 3 acciones posibles (y "None" para saber que aún no han elegido)
    public enum Action { None, Recargar, Disparar, Proteger }

    [Header("Estado de la Partida")]
    public Action hostAction = Action.None;
    public Action clientAction = Action.None;

    public int hostBullets = 0;
    public int clientBullets = 0;

    // Esta función la llamarán los botones de la interfaz
    public void SelectAction(bool isHost, int actionIndex)
    {
        Action chosenAction = (Action)actionIndex;

        // Bloqueo de seguridad: No puedes disparar si no tienes balas
        if (chosenAction == Action.Disparar)
        {
            if (isHost && hostBullets <= 0) return;
            if (!isHost && clientBullets <= 0) return;
        }

        // Guardamos la decisión de quien presionó el botón
        if (isHost) hostAction = chosenAction;
        else clientAction = chosenAction;

        // ¿Ya eligieron los dos? ¡Es hora de resolver el turno!
        if (hostAction != Action.None && clientAction != Action.None)
        {
            EvaluateTurn();
        }
    }

    private void EvaluateTurn()
    {
        Debug.Log("Host eligió: " + hostAction + " | Client eligió: " + clientAction);

        // 1. Gastamos las balas de los que dispararon
        if (hostAction == Action.Disparar) hostBullets--;
        if (clientAction == Action.Disparar) clientBullets--;

        // 2. Sumamos las balas de los que recargaron
        if (hostAction == Action.Recargar) hostBullets++;
        if (clientAction == Action.Recargar) clientBullets++;

        // 3. Evaluamos quién muere
        bool hostDies = (clientAction == Action.Disparar && hostAction != Action.Proteger);
        bool clientDies = (hostAction == Action.Disparar && clientAction != Action.Proteger);

        if (hostDies && clientDies)
        {
            Debug.Log("¡EMPATE! Ambos se dispararon al mismo tiempo.");
        }
        else if (hostDies)
        {
            Debug.Log("¡GANA EL CLIENTE!");
        }
        else if (clientDies)
        {
            Debug.Log("¡GANA EL HOST!");
        }
        else
        {
            Debug.Log("Nadie muere. Pasamos al siguiente turno.");
        }

        // 4. Reiniciamos la elección para el siguiente turno
        hostAction = Action.None;
        clientAction = Action.None;
    }
}