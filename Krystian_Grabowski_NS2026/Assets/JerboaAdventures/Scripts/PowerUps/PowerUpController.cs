using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpController : MonoBehaviour
{

    private Dictionary<PowerUp, float> active = new Dictionary<PowerUp, float>();

    public void Activate(PowerUp powerUp) => Activate(powerUp, powerUp.duration);
    public void Activate(PowerUp powerUp, float time)
    {
        if(active.TryGetValue(powerUp, out float left))powerUp.Refresh(gameObject);
        else powerUp.Activate(gameObject);
        active[powerUp] = Mathf.Max(left, time);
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
