using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class PlayerSword : MonoBehaviour
{
    private bool hasSword;
    private SpriteRenderer sprite;
    [SerializeField]private Projectile projectile;
    [SerializeField]private float cooldown = 0.4f;
    private float nextShotTime;

    private void Awake() => sprite = GetComponent<SpriteRenderer>();

    private void Update()
    {
        TryShoot();
    }

    public void SwordEnable() => hasSword = true;
    public void SwordDisable() => hasSword = false;

    private void TryShoot()
    {
        if(!hasSword || !Input.GetKeyDown(KeyCode.Q) || Time.time < nextShotTime )return;
            nextShotTime = Time.time + cooldown;
            Projectile shot = Instantiate(projectile, transform.position, quaternion.identity);
            shot.Launch(sprite.flipX ? -1f : 1f);
        
    }

}
