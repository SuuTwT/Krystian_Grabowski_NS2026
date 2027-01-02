using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDash : MonoBehaviour
{

    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    public float dashSpeed = 15;
    [SerializeField]private float dashTime = 0.2f;
    public bool isDashing{get; private set;}
    private bool hasGlasses = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    private IEnumerator Dash(float direction)
    {
        isDashing = true;
        float oldGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        rb.velocity = new Vector2(direction * dashSpeed, 0f);
        yield return new WaitForSeconds(dashTime);
        rb.gravityScale = oldGravity;
        isDashing = false;
    }

    public void DashEnable() => hasGlasses = true;
    public void DashDisable() => hasGlasses = false;

    public void TryDash()
    {
        if (hasGlasses == false || isDashing == true || !Input.GetKeyDown(KeyCode.LeftShift)) return;
        else
        {
            float dir = sprite.flipX ? -1f : 1f;
            StartCoroutine(Dash(dir));
        }
    }

}
