using System;
using UnityEngine;


[RequireComponent(typeof(Movement), typeof(Health), typeof(FallDeath))]
[RequireComponent(typeof(PlayerRaycast), typeof(PlayerInputReader), typeof(PlayerJump))]
[RequireComponent(typeof(PlayerDash), typeof(PlayerGrapple))]
public class PlayerController : MonoBehaviour
{
    private Movement movement;
    private PlayerInputReader input;
    private PlayerJump jump;
    private PlayerRaycast raycast;
    private Health health;
    private PlayerDash dash;
    private PlayerGrapple grapple;

    void Awake()
    {
        movement = GetComponent<Movement>();
        input = GetComponent<PlayerInputReader>();
        jump = GetComponent<PlayerJump>();
        raycast = GetComponent<PlayerRaycast>();
        health = GetComponent<Health>();
        dash = GetComponent<PlayerDash>();
        grapple = GetComponent<PlayerGrapple>();
    }

    void Update()
    {
        dash.TryDash();
        if(dash.isDashing)grapple.Detach();
        else
        {
            if(grapple.isAttached && Input.GetKeyDown(KeyCode.Space))
            {   
                grapple.Detach();
                jump.AllowOneJump();
            }
            if(grapple.isAttached && !jump.isGrounded)movement.Swing(input.playerDirection);
            else movement.Move(input.playerDirection);    
            jump.Jump();
        }
        raycast.PlayerRay(jump.jumpForce);
    }

    void OnEnable() => health.Die += HandleDeath;
    void OnDisable() => health.Die -= HandleDeath;

    //Death handler will delete player if he dies (jeszcze nie mam animacji :c)
    //DO POPRAWY GDY BĘDĄ ANIMACJE
    void HandleDeath() => Destroy(gameObject);

}
