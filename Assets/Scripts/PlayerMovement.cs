using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.VisualScripting;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float deadzone = 0.4f;

    [Header("Coffee Slip Settings")]
    [SerializeField] private float slipForce = 2.5f;
    [SerializeField] private float slipDuration = 0.4f;
    [SerializeField] private float spinSpeed = 0.05f;   // Lower = faster rotation cycle (e.g. 0.03 ultra fast, 0.08 slower)
    [SerializeField] private float stunDuration = 0.3f;  // Seconds player movement stays frozen after the slip

    public bool canMove = true;

    private Rigidbody2D rb;
    private Animator animator;
    private InputAction moveAction;
    private Vector2 input;
    private Vector2 lastFacing = Vector2.down;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        moveAction = GetComponent<PlayerInput>().actions["Move"];

        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }

    private void Update()
    {
        if (!canMove) return;

        Vector2 raw = moveAction.ReadValue<Vector2>();
        input = raw.magnitude > deadzone ? raw.normalized : Vector2.zero;

        bool walking = input != Vector2.zero;
        animator.SetBool("IsWalking", walking);

        if (walking)
        {
            if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            {
                lastFacing = new Vector2(Mathf.Sign(input.x), 0f);
            }
            else
            {
                lastFacing = new Vector2(0f, Mathf.Sign(input.y));
            }

            animator.SetFloat("InputX", lastFacing.x);
            animator.SetFloat("InputY", lastFacing.y);
            animator.SetFloat("LastInputX", lastFacing.x);
            animator.SetFloat("LastInputY", lastFacing.y);
        }
        else
        {
            animator.SetFloat("InputX", 0f);
            animator.SetFloat("InputY", 0f);
            animator.SetFloat("LastInputX", lastFacing.x);
            animator.SetFloat("LastInputY", lastFacing.y);
        }
    }

    private void FixedUpdate()
    {
        if (!canMove) return;
        rb.linearVelocity = input * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("CoffeeSpill"))
        {
            bool isShieldActive = false;

            if (Variables.Object(gameObject).IsDefined("IsShieldActive"))
            {
                isShieldActive = (bool)Variables.Object(gameObject).Get("IsShieldActive");
            }
            else
            {
                Transform shieldChild = transform.Find("Shield");
                if (shieldChild != null && shieldChild.gameObject.activeSelf)
                {
                    isShieldActive = true;
                }
            }

            if (isShieldActive) return;

            Vector2 slipDirection = rb.linearVelocity.sqrMagnitude > 0.01f
                ? rb.linearVelocity.normalized
                : Vector2.up;

            TriggerSlip(slipDirection);
        }
    }

    public void TriggerSlip(Vector2 pushDirection)
    {
        if (!canMove) return;
        StartCoroutine(SlipRoutine(pushDirection));
    }

    private IEnumerator SlipRoutine(Vector2 pushDirection)
    {
        canMove = false;

        Vector2 savedFacing = lastFacing;

        Vector2 forceDir = pushDirection.sqrMagnitude > 0.01f ? pushDirection.normalized : Vector2.up;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(forceDir * slipForce, ForceMode2D.Impulse);

        Vector2[] panicDirs = { Vector2.left, Vector2.right, Vector2.up, Vector2.down };
        float timer = 0f;
        int dirIndex = 0;

        animator.SetBool("IsWalking", true);

        // Phase 1: Rapid 4-Way Direction Cycle during slip
        while (timer < slipDuration)
        {
            timer += Time.deltaTime;

            if (timer >= dirIndex * spinSpeed)
            {
                Vector2 dir = panicDirs[dirIndex % panicDirs.Length];
                animator.SetFloat("InputX", dir.x);
                animator.SetFloat("InputY", dir.y);
                animator.SetFloat("LastInputX", dir.x);
                animator.SetFloat("LastInputY", dir.y);
                dirIndex++;
            }

            yield return null;
        }

        // Phase 2: Snap back to original facing direction & kill slide momentum
        rb.linearVelocity = Vector2.zero;
        animator.SetFloat("InputX", 0f);
        animator.SetFloat("InputY", 0f);
        animator.SetFloat("LastInputX", savedFacing.x);
        animator.SetFloat("LastInputY", savedFacing.y);
        animator.SetBool("IsWalking", false);

        // Phase 3: Stun / Freeze movement for a moment
        if (stunDuration > 0f)
        {
            yield return new WaitForSeconds(stunDuration);
        }

        // Restore player movement controls
        canMove = true;
    }
}