using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private PlayerInput playerInput;
    private InputAction jumpAction;

    private int count;

    private float movementX;
    private float movementY;

    public float speed = 0;

    public float jumpForce = 8f;

    public TextMeshProUGUI countText;

    public GameObject winTextObject;

    private int jumpsRemaining;
    private bool jumpPressed;

    private const float GroundNormalYMin = 0.6f;
    private const float MaxUpwardVelocityForGrounded = 0.1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
        jumpAction = playerInput.actions["Jump"];
    }

    private void Start()
    {
        count = 0;
        jumpsRemaining = 2;

        SetCountText();
        winTextObject.SetActive(false);
    }

    private void Update()
    {
        if (jumpAction.WasPressedThisFrame())
            jumpPressed = true;
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);

        if (jumpPressed)
        {
            if (jumpsRemaining > 0)
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                jumpsRemaining--;
            }
            jumpPressed = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        RefillIfGrounded(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        RefillIfGrounded(collision);
    }

    private void RefillIfGrounded(Collision collision)
    {
        if (rb.linearVelocity.y > MaxUpwardVelocityForGrounded)
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint contact = collision.GetContact(i);
            if (contact.normal.y > GroundNormalYMin)
            {
                jumpsRemaining = 2;
                return;
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count = count + 1;
            SetCountText();
        }
    }

    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();

        if (count >= 12)
            winTextObject.SetActive(true);
    }
}
