using UnityEngine;

public class FallDeath : MonoBehaviour
{
    [SerializeField] private float minY = -7f;

    void Update()
    {
        if(transform.position.y >= minY)return;
        if(TryGetComponent(out Health health))health.Kill();
        else Destroy(gameObject);
    }
}
