using UnityEngine;

public class Movement : MonoBehaviour
{
    private SpriteRenderer sprite;
    [SerializeField] private float speed;
    private float speedModifier = 1;

    void Awake() =>  sprite = GetComponent<SpriteRenderer>();

    public void Move(Vector2 direction)
    {
        Vector3 moveDirection = new Vector3(direction.x, direction.y, 0f);
        transform.position += moveDirection * speed * speedModifier * Time.deltaTime;

        if (direction.x != 0) sprite.flipX = direction.x < 0;

    }

    public void SetSpeedModifier(int modifier) => speedModifier = modifier;


    public void ResetSpeedModifier() => speedModifier = 1;

}
