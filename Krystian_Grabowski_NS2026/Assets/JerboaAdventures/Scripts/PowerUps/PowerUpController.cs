using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpController : MonoBehaviour
{

    private Dictionary<PowerUp, float> active = new Dictionary<PowerUp, float>();

    public void Activate(PowerUp powerUp)
    {
        if(!active.ContainsKey(powerUp))powerUp.Activate(gameObject);
        active[powerUp] = powerUp.duration;
    }

    void Update()
    {
        foreach(PowerUp powerUp in new List<PowerUp>(active.Keys))
        {
            active[powerUp] -= Time.deltaTime;
            
            if(active[powerUp] <= 0)
            {
                powerUp.Deactivate(gameObject);
                active.Remove(powerUp);
            }
        }
    }

}
