using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PowerUps/Bow")]

public class Bow : PowerUp
{
    public override void Activate(GameObject player) => player.GetComponent<Movement>().SetSpeedModifier(2);
    public override void Deactivate(GameObject player) => player.GetComponent<Movement>().ResetSpeedModifier();

}
