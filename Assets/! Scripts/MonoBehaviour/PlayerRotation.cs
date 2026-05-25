using UnityEngine;

public class PlayerRotation : MonoBehaviour
{
    [field: SerializeField]
    public float Speed { get; set; } = 10f;
    [field: SerializeField]
    public float AngleLimit { get; set; } = 30f;

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        RotatePlayer();
    }

    private void RotatePlayer()
    {
        // check velocity and rotate the bird accordingly
        float angle = Mathf.Clamp(rb.linearVelocity.y * Speed, -AngleLimit, AngleLimit);
        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * 5f
        );
    }
}
