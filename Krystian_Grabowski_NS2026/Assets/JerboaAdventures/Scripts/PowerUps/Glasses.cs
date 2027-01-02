using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PowerUps/Glasses")]
public class Glasses : PowerUp
{

    public override void Activate(GameObject player) => player.GetComponent<PlayerDash>().DashEnable();
    public override void Deactivate(GameObject player) => player.GetComponent<PlayerDash>().DashDisable();
    
}

