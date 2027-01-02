using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PowerUps/Scarf")]

public class Scarf : PowerUp
{
    public override void Activate(GameObject player) => player.GetComponent<PlayerGrapple>().ScarfEnable();
    public override void Deactivate(GameObject player) => player.GetComponent<PlayerGrapple>().ScarfDisable();

}
