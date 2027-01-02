using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PowerUp : ScriptableObject
{
    public float duration = 30;

    public abstract void Activate(GameObject player);
    public abstract void Deactivate(GameObject player);

    public virtual void Refresh(GameObject player){}

}
