using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting.ReorderableList.Element_Adder_Menu;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class Assignment2 : MonoBehaviour
{
    public Gradient Gradient;
    public List<GameObject> Objects = new List<GameObject>();
    // Start is called before the first frame update
    void Start()
    {

    }

        // Update is called once per frame
    void Update()
    {
        foreach(GameObject element in Objects)
        {
            if (element.GetComponent<SpriteRenderer>())
            {
                Square(element.GetComponent<SpriteRenderer>());
            }
            else if (element.GetComponent<MeshRenderer>())
            {
                Cube(element.transform);
            }
            
        }
    }

    public void Square(SpriteRenderer sprite)
    {
        sprite.color = Gradient.Evaluate(sprite.gameObject.transform.position.y);    
    }

    public void Cube(Transform tran)
    {
        tran.rotation = Quaternion.Euler((tran.position.x/10) * 360, 0, 0);
    }

}