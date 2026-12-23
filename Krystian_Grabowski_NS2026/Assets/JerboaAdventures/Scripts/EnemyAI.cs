using System.Collections;
using System.Collections.Generic;
using UnityEditor.Tilemaps;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{

    public int enemySpeed;
    public int xMoveDirection;
    private SpriteRenderer sprite;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {

    RaycastHit2D hit = Physics2D.Raycast(transform.position, new Vector2(xMoveDirection, 0));
    gameObject.GetComponent<Rigidbody2D>().velocity = new Vector2(xMoveDirection, 0) * enemySpeed;
    if (hit.distance < 0.7f)
        {
            Flip();
            if (hit.collider.tag == "Player")
            {
                Destroy(hit.collider.gameObject);
            }
        }
    }
    

    void Flip()
    {
        if ( xMoveDirection > 0)
        {
            sprite.flipX = true;
            xMoveDirection = -1;
        }else
        {
            sprite.flipX = false;
            xMoveDirection = 1;
        }
    }
}
