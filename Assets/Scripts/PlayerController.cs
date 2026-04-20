using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 10f;

    [Header("Jump")]
    public float jumpForce = 7f;

    [Header("UI")]
    public TextMeshProUGUI countText;
    public GameObject winTextObject;

    private Rigidbody rb;
    private float movementX;
    private float movementY;

    private int pickupCount;
    private int totalPickups;

    // Double jump tracking
    private int jumpsRemaining;
    private const int MaxJumps = 2;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        pickupCount = 0;
        jumpsRemaining = MaxJumps;
        isGrounded = false;

        winTextObject.SetActive(false);

        totalPickups = GameObject.FindGameObjectsWithTag("PickUp").Length;
        SetCountText();
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void Update()
    {
        // Double jump: triggered by spacebar; allowed when jumpsRemaining > 0
        if (Keyboard.current.spaceKey.wasPressedThisFrame && jumpsRemaining > 0)
        {
            // Reset vertical velocity before applying jump force for consistent jump height
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpsRemaining--;
            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }

    void OnCollisionEnter(Collision collision)
    {
        // Check if the ball is touching the ground (or any ground-tagged surface)
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            jumpsRemaining = MaxJumps;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            pickupCount++;
            SetCountText();
        }
    }

    void SetCountText()
    {
        countText.text = "Count: " + pickupCount.ToString();

        if (pickupCount >= totalPickups)
        {
            winTextObject.SetActive(true);
        }
    }
}
