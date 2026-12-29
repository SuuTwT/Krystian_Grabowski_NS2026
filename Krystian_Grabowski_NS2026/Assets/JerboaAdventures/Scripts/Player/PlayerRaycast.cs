using UnityEngine;

public class PlayerRaycast : MonoBehaviour
{
    [SerializeField]private float playerRaycastDistance = 0.9f;

    public void PlayerRay(float jumpForce)
    {
        RaycastHit2D rayUp = Physics2D.Raycast(transform.position, Vector2.up);
        if(rayUp.collider != null && rayUp.distance < playerRaycastDistance && rayUp.collider.tag == "Brick")
        {
            Destroy(rayUp.collider.gameObject);
            GetComponent<Rigidbody2D>().AddForce(Vector2.down * jumpForce, ForceMode2D.Impulse);
        }

        RaycastHit2D rayDown = Physics2D.Raycast(transform.position, Vector2.down);
        if(rayDown.collider != null && rayDown.distance < playerRaycastDistance && rayDown.collider.tag == "Enemy")
        {
            rayDown.collider.gameObject.GetComponent<Rigidbody2D>().AddForce (Vector2.right * 200);
            rayDown.collider.gameObject.GetComponent<Rigidbody2D>().gravityScale = 8;
            rayDown.collider.gameObject.GetComponent<Rigidbody2D>().freezeRotation = false;
            rayDown.collider.gameObject.GetComponent<BoxCollider2D>().enabled = false;
            rayDown.collider.gameObject.GetComponent<EnemyController>().enabled = false;
            GetComponent<Rigidbody2D>().AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }
}


