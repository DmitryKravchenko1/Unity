using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float speed = 5f;
    [SerializeField]
    private float jump = 5f;

    private Rigidbody rb;
    private InputUserActions inputActions;
    private Vector2 moveInput;
    private bool isJumpPressed;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        inputActions = new InputUserActions();

        inputActions.Player.Move.performed += ctx =>
        {
            moveInput = ctx.ReadValue<Vector2>();
        };
        inputActions.Player.Move.canceled += ctx =>
        {
            moveInput = Vector2.zero;
        };
        inputActions.Player.Jump.performed += ctx =>
        {
            isJumpPressed = true;
        };
    }

    void OnEnable() => inputActions.Enable();
    void OnDisable() => inputActions.Disable();

    void FixedUpdate()
    {
        var direction = new Vector3(moveInput.x, 0, moveInput.y);
        Vector3 move = transform.position + (direction * speed) * Time.fixedDeltaTime;
        rb.MovePosition(move);

        if (isJumpPressed && Mathf.Abs(rb.linearVelocity.y) < 0.01f)
        {
            rb.AddForce(Vector3.up * jump, ForceMode.Impulse);
        }

        isJumpPressed = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Trigger"))
        {
            GetComponent<Renderer>().material.color = Random.ColorHSV();
        }
    }
}
