using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Moves the player with the "Move" action (WASD / arrows / gamepad stick).
/// Input is read in Update, physics is applied in FixedUpdate.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 7f;

    private Rigidbody rb;
    private InputAction moveAction;
    private Vector3 startPosition;
    private Vector2 moveInput;
    private bool canMove = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;

        // Project-wide actions from Assets/InputSystem_Actions.inputactions
        moveAction = InputSystem.actions.FindAction("Player/Move");
    }

    private void Update()
    {
        moveInput = canMove ? moveAction.ReadValue<Vector2>() : Vector2.zero;
    }

    private void FixedUpdate()
    {
        Vector2 input = Vector2.ClampMagnitude(moveInput, 1f);
        Vector3 velocity = new Vector3(input.x, 0f, input.y) * moveSpeed;
        velocity.y = rb.linearVelocity.y; // keep gravity
        rb.linearVelocity = velocity;
    }

    public void SetCanMove(bool value)
    {
        canMove = value;
        if (!canMove) rb.linearVelocity = Vector3.zero;
    }

    public void ResetToStart()
    {
        rb.linearVelocity = Vector3.zero;
        rb.position = startPosition;
        transform.position = startPosition;
        canMove = true;
    }
}
