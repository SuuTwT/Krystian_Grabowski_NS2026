using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PowerUps/Hat")]
public class Hat : PowerUp
{
    public override void Activate(GameObject player) => player.GetComponent<PlayerGlide>().glideEnable();
    public override void Deactivate(GameObject player) => player.GetComponent<PlayerGlide>().glideDisable();
}
