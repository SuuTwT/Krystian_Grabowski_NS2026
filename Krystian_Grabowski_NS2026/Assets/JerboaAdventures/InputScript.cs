using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class InputScript : MonoBehaviour
{
    public float speed = 5;
    public float jumpForce = 10;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    public bool canJump = true;


    
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        transform.position = new Vector3(transform.position.x + horizontal * speed * Time.deltaTime, transform.position.y, transform.position.z);

        if (horizontal != 0)
        {
            sprite.flipX = horizontal < 0;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (canJump == true)
            {
                canJump = false;
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }

        } 
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Win"))
        {
            Debug.Log("Win");
        }else if (collision.CompareTag("Lose"))
        {
            Debug.Log("Lose");
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            canJump = true;
        }
    }

}
