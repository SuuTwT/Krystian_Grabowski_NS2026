using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PowerUps/Sparkle")]

public class Sparkle : PowerUp
{

    [SerializeField] private PowerUp[] powers;

    public override void Activate(GameObject player)
    {
        PowerUpController controller = player.GetComponent<PowerUpController>();
        foreach(PowerUp power in powers)controller.Activate(power, duration);
    }

    public override void Refresh(GameObject player) => Activate(player);

    public override void Deactivate(GameObject player){}

}
