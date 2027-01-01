using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

[CreateAssetMenu(menuName = "PowerUps/Boots")]

public class Boots : PowerUp
{
    public override void Activate(GameObject player) => player.GetComponent<PlayerJump>().bootsEnable();
    public override void Deactivate(GameObject player) => player.GetComponent<PlayerJump>().bootsDisable();
}
