using UnityEngine;

[RequireComponent(typeof(Health), typeof(Movement), typeof(FallDeath))]

public class EnemyController : MonoBehaviour
{
    public int enemySpeed;
    public int xMoveDirection;
    private Health health;
    private Movement movement;

    void Awake()
    {
        health = GetComponent<Health>();
        movement = GetComponent<Movement>();
    }

    // Update is called once per frame
    void Update()
    {
        EnemyRaycast();
    }
    
    void OnEnable() => health.Die += HandleDeath;
    void OnDisable() => health.Die -= HandleDeath;

    void EnemyRaycast()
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
            xMoveDirection = -1;
        }else
        {
            xMoveDirection = 1;
        }
    }

    void HandleDeath() => Destroy(gameObject);
}
