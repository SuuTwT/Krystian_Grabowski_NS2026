using UnityEngine;
using System;
using Unity.PlasticSCM.Editor.WebApi;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHP = 3;
    private int HP;
    public event Action Die;
    
    private void Awake() => HP = maxHP;

    public void TakeDamage(int dmg)
    {
        if(HP <= 0)return;
        HP -= dmg;
        if(HP <= 0)Die?.Invoke();

    }

    public void Kill() => TakeDamage(HP);

}
