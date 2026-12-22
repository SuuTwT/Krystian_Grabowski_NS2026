using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wheel : MonoBehaviour
{

    //Czy koło skręca
    public bool canSteer;
    //Wheel Collider
    public WheelCollider collider;
    //Reprezentacja graficzna w tym przypadku będzie to obiekt Wheel render holder
    public Transform render;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        //Jeżeli skręca ustawiamy obrót
        if (canSteer)
        {
            render.localEulerAngles = new Vector3(render.localEulerAngles.x, collider.steerAngle - render.localEulerAngles.z, render.localEulerAngles.z);
        }
        //Koło obraca się zgodnie z prędkością fizyczną
        render.Rotate(collider.rpm / 60 * 360 * Time.deltaTime, 0, 0);

    }
}
