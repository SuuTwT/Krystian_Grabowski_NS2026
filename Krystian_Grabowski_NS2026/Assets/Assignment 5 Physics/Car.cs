using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Car : MonoBehaviour
{

public float driveSpeed = 1000;
public float steerSpeed = 40;

//Lista kół
public List<Wheel> wheels;

//RigidBody Auta
public Rigidbody rb;
//Centrum masy
public Transform centerOfMass;

    // Update is called once per frame
    void FixedUpdate()
    {
        //Input + prędkość
        float inputV = Input.GetAxis("Vertical") * driveSpeed;
        //Input + prędkość skrętu
        float inputX = Input.GetAxis("Horizontal") * steerSpeed;

        //Nadawanie prędkości i obrotu
        foreach (Wheel wheel in wheels)
        {
            //prędkość
            wheel.collider.motorTorque = inputV;

            //Ustawiam obrót tylko jeśli koło może skręcać
            if (wheel.canSteer)
            {
                wheel.collider.steerAngle = inputX;
            }
        }

        //Aktualizuje pozycję centrum masy
        //Tą logikę można przenieść do void Start()
        rb.centerOfMass = centerOfMass.localPosition;
    }
}
