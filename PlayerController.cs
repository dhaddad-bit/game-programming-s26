using UnityEngine;

public class PlayerController : MonoBehaviour {

    public float speed;
    public float jumpForce = 7.0f;
    public float groundCheckDistance = 0.55f;
    public LayerMask groundLayers = ~0;

    private Rigidbody _playerBody;
    private bool _jumpRequested;
    private int _jumpsRemaining;

    private const int MaxJumpCount = 2;

    void Start() {
        _playerBody = GetComponent<Rigidbody>();
        _jumpsRemaining = MaxJumpCount;
    }

    void Update() {
        if (Input.GetKeyDown("space")) {
            _jumpRequested = true;
        }
    }

    void FixedUpdate() {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        if (IsGrounded()) {
            _jumpsRemaining = MaxJumpCount;
        }

        if (_jumpRequested && _jumpsRemaining > 0) {
            Vector3 velocity = _playerBody.linearVelocity;
            velocity.y = 0.0f;
            _playerBody.linearVelocity = velocity;
            _playerBody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            _jumpsRemaining--;
        }
        _jumpRequested = false;

        Vector3 move = new Vector3 (x, 0.0f, z);
        _playerBody.AddForce (move * speed);
    }

    void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag ("Pickup")) {
            other.gameObject.SetActive (false);
        }
    }

    bool IsGrounded() {
        return Physics.Raycast(
            transform.position,
            Vector3.down,
            groundCheckDistance,
            groundLayers,
            QueryTriggerInteraction.Ignore
        );
    }

}
