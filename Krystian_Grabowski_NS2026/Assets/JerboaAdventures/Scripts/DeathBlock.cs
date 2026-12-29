using UnityEngine;

public class DeathBlock : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player" && collision.TryGetComponent(out Health health))health.Kill();
    }
}
