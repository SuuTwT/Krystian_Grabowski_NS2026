using UnityEngine;

public class Movement : MonoBehaviour
{
    private SpriteRenderer sprite;
    [SerializeField] private float speed;

    void Awake() =>  sprite = GetComponent<SpriteRenderer>();

    public void Move(Vector2 direction)
    {
        Vector3 moveDirection = new Vector3(direction.x, direction.y, 0f);
        transform.position += moveDirection * speed * Time.deltaTime;

        if (direction.x != 0) sprite.flipX = direction.x < 0;

    }
}
