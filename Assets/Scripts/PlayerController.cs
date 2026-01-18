using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public Rigidbody2D rb;
    [SerializeField] private float moveX;

    void Awake() 
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update() 
    {
        moveX = Input.GetAxis("Horizontal") * moveSpeed;
    }

    private void FixedUpdate() 
    {
        Vector2 velocity = rb.linearVelocity;
        velocity.x = moveX;
        rb.linearVelocity = velocity;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("PlatformaDestoy"))
        {
            Destroy(this);
        }
    }

}
