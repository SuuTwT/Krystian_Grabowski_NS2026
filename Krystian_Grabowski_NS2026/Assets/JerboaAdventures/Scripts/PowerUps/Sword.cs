using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PowerUps/Sword")]

public class Sword : PowerUp
{
    public override void Activate(GameObject player) => player.GetComponent<PlayerSword>().SwordEnable();
    public override void Deactivate(GameObject player) => player.GetComponent<PlayerSword>().SwordDisable();

}
