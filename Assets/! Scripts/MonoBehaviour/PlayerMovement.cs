using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [field: SerializeField]
    public float JumpForce { get; set; } = 5f;
    [field: SerializeField]
    public ParticleSystem JumpFX { get; set; }

    private Rigidbody2D rb;
    private PlayerInput input;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInput>();
    }

    private void Start()
    {
        input.actions["Jump"].performed += OnJumpPerformed;
    }

    private void OnDestroy()
    {
        input.actions["Jump"].performed -= OnJumpPerformed;
    }

    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        Jump();
    }

    private void Jump()
    {
        GameManager.Instance.ResumeGame();

        rb.linearVelocityY = JumpForce;

        if (rb.linearVelocityY > 0) 
        { 
            AudioManager.Instance.JumpSFX.Play();
            Instantiate(JumpFX, transform.position, JumpFX.transform.rotation);
        }
    }
}
