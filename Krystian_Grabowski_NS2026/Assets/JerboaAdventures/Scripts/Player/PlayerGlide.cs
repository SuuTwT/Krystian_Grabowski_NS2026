using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGlide : MonoBehaviour
{
    private bool hasHat = false;
    [SerializeField] private float maxFallSpeed = 2;
    private Rigidbody2D rb;

    void Awake() => rb = GetComponent<Rigidbody2D>();

    void FixedUpdate()
    {
        if(hasHat == true && Input.GetKey(KeyCode.Space) && rb.velocity.y < 0)
        {
            float newY = Mathf.Max(rb.velocity.y, -maxFallSpeed);
            rb.velocity = new Vector2(rb.velocity.x, newY);
        }
    }

    public void glideEnable()
    {
        hasHat = true;
    }

    public void glideDisable()
    {
        hasHat = false;
    }
}
