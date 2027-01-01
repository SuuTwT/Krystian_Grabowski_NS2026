using UnityEngine;

public class Pickup : MonoBehaviour
{
    [SerializeField] private PowerUp powerUp;
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent(out PowerUpController controller))
        {
            controller.Activate(powerUp);
            Destroy(gameObject);
        }
    }
}