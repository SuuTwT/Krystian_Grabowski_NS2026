using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Armata : MonoBehaviour
{

    public GameObject projectile;
    public Transform shootPoint;
    public float shootSpeed = 10;
    public float rotateSpeed = 10;
    [SerializeField]private float force;
    public float maxForce = 5;
    public int loadingSpeed = 2;
    public Gradient gradient;
    public SpriteRenderer fill;
    void Start()
    {
        
    }

    void Update()
    {
        //rotacja
        transform.Rotate(0, 0, -rotateSpeed * Time.deltaTime * Input.GetAxis("Horizontal"));

        //ładowanie prędkości
        if (Input.GetKey(KeyCode.Space))
        {
            if(force < maxForce)
            {
                force += Time.deltaTime * loadingSpeed;
            }
           
        }

        //Fill
        fill.color = gradient.Evaluate(force / maxForce);

        //spawn
        if (Input.GetKeyUp(KeyCode.Space))
        {
            GameObject spawned = Instantiate(projectile, shootPoint.position, shootPoint.rotation, null);
            Rigidbody2D spawnedRB = spawned.GetComponent<Rigidbody2D>();
            spawnedRB.AddForce(transform.up.normalized * shootSpeed * force, ForceMode2D.Impulse);

            force = 0;
        }
    }
}
