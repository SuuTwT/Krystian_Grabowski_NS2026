using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public Gradient gradient;
    public SpriteRenderer fill;

    [SerializeField] private float time;
    public float maxTime = 5;
    public int loadingSpeed = 2;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetKey(KeyCode.R))
        {
            if(time < maxTime)
            {
                time += Time.deltaTime * loadingSpeed;
            }
           
        }
        else
        {
            time = 0;
        }

        fill.color = gradient.Evaluate(time/maxTime);

        if (time >= 5)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

    }
}
