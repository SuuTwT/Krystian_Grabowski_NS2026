using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Movement))]
public class Projectile : MonoBehaviour
{
    private Movement movement;
    private float direction;

    void Awake()
    {
        movement = GetComponent<Movement>();
        Destroy(gameObject, 3f);
    }

    public void Launch(float playerDirection) => direction = playerDirection;

    void Update() => movement.Move(direction);

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player") return;
        if(collision.isTrigger) return;
        Destroy(gameObject);
    }

}
