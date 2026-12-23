using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InputScript : MonoBehaviour
{
    public float speed = 5;
    public float jumpForce = 10;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    public bool canJump = true;
    public float playerRaycastDistance = 0.9f;


    
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        JerboaMovement();
        PlayerRaycast();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            canJump = true;
        }
    }

    void JerboaMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        transform.position = new Vector3(transform.position.x + horizontal * speed * Time.deltaTime, transform.position.y, transform.position.z);

        if (horizontal != 0)
        {
            sprite.flipX = horizontal < 0;
        }

        if (Input.GetKeyDown(KeyCode.Space) && canJump == true)
        {
                canJump = false;
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        } 
    }

    void PlayerRaycast()
    {
        RaycastHit2D rayUp = Physics2D.Raycast(transform.position, Vector2.up);
        if(rayUp.collider != null && rayUp.distance < playerRaycastDistance && rayUp.collider.tag == "Brick")
        {
            Destroy(rayUp.collider.gameObject);
            GetComponent<Rigidbody2D>().AddForce(Vector2.down * jumpForce, ForceMode2D.Impulse);
        }

        RaycastHit2D rayDown = Physics2D.Raycast(transform.position, Vector2.down);
        if(rayDown.collider != null && rayDown.distance < playerRaycastDistance && rayDown.collider.tag == "Enemy")
        {
            GetComponent<Rigidbody2D>().AddForce (Vector2.up * jumpForce, ForceMode2D.Impulse);
            rayDown.collider.gameObject.GetComponent<Rigidbody2D>().AddForce (Vector2.right * 200);
            rayDown.collider.gameObject.GetComponent<Rigidbody2D>().gravityScale = 8;
            rayDown.collider.gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
            rayDown.collider.gameObject.GetComponent<BoxCollider2D>().enabled = false;
            rayDown.collider.gameObject.GetComponent<EnemyAI>().enabled = false;
        }
    }
}
