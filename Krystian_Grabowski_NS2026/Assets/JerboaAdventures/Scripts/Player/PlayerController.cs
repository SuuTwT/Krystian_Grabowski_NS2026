using UnityEngine;


[RequireComponent(typeof(Movement), typeof(Health), typeof(FallDeath))]
[RequireComponent(typeof(PlayerRaycast), typeof(PlayerInputReader), typeof(PlayerJump))]
public class PlayerController : MonoBehaviour
{
    private Movement movement;
    private PlayerInputReader input;
    private PlayerJump jump;
    private PlayerRaycast raycast;
    private Health health;

    void Awake()
    {
        movement = GetComponent<Movement>();
        input = GetComponent<PlayerInputReader>();
        jump = GetComponent<PlayerJump>();
        raycast = GetComponent<PlayerRaycast>();
        health = GetComponent<Health>();
    }

    void Update()
    {
        movement.Move(new Vector2(input.playerDirection, 0f));
        jump.Jump();
        raycast.PlayerRay(jump.jumpForce);
    }

    void OnEnable() => health.Die += HandleDeath;
    void OnDisable() => health.Die -= HandleDeath;

    //Death handler will delete player if he dies (jeszcze nie mam animacji :c)
    //DO POPRAWY GDY BĘDĄ ANIMACJE
    void HandleDeath() => Destroy(gameObject);

}
