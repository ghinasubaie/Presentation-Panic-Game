using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float deadzone = 0.4f;

    private Rigidbody2D rb;
    private Animator animator;
    private InputAction moveAction;
    private Vector2 input;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        moveAction = GetComponent<PlayerInput>().actions["Move"];
    }

    private void Update()
    {
        // Read the Move action (keyboard and controller both feed it)
        Vector2 raw = moveAction.ReadValue<Vector2>();

        // Ignore stick noise, and make every direction full strength
        input = raw.magnitude > deadzone ? raw.normalized : Vector2.zero;

        bool walking = input != Vector2.zero;
        animator.SetBool("IsWalking", walking);

        if (walking)
        {
            animator.SetFloat("InputX", input.x);
            animator.SetFloat("InputY", input.y);
            animator.SetFloat("LastInputX", input.x);
            animator.SetFloat("LastInputY", input.y);
        }
        else
        {
            animator.SetFloat("InputX", 0f);
            animator.SetFloat("InputY", 0f);
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = input * speed;
    }
}