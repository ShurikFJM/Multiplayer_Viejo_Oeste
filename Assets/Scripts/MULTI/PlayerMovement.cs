using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 10.0f;

    private Vector2 move;

    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    void Update()
    {

        transform.Translate(move.x * speed * Time.deltaTime, 0, move.y * speed * Time.deltaTime);
    }
}