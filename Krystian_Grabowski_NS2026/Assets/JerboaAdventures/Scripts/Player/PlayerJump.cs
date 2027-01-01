using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    private Rigidbody2D rb;
    private int jumpAmount = 1;
    public float jumpForce;
    private int maxJumps = 1;

    void Awake() => rb = GetComponent<Rigidbody2D>();

    public void Jump()
    {
        if(Input.GetKeyDown(KeyCode.Space) && jumpAmount >= 1)
        {
            jumpAmount--;
            rb.velocity = new Vector2(rb.velocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Ground")jumpAmount = maxJumps;
    }
    public void bootsEnable()
    {
        maxJumps = 2;
        jumpAmount++;
    }
    public void bootsDisable()
    {
        maxJumps = 1;
        jumpAmount = Mathf.Min(jumpAmount, maxJumps);
    }
}
