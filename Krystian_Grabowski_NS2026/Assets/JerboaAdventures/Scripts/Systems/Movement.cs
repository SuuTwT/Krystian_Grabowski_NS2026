using UnityEngine;

public class Movement : MonoBehaviour
{
    private SpriteRenderer sprite;
    [SerializeField] private float speed;
    private float speedModifier = 1;
    private Rigidbody2D rb;
    [SerializeField] private float swingForce = 10f;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }  

    public void Move(float direction)
    {
        rb.velocity = new Vector2(direction * speed * speedModifier, rb.velocity.y);

        if(direction != 0) sprite.flipX = direction < 0;

    }

    public void Swing(float horizontal)
    {
        rb.AddForce(Vector2.right * horizontal * swingForce);
        if(horizontal != 0)sprite.flipX = horizontal < 0;
    }

    public void SetSpeedModifier(int modifier) => speedModifier = modifier;


    public void ResetSpeedModifier() => speedModifier = 1;

}
