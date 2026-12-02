using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slime : MonoBehaviour
{

    //Ta referencja jest pusta, zostaje uzupełniona podczas pierwszego HIT()
    private Rigidbody2D rb;

    public SpriteRenderer sprite;
    public Gradient hpColor;

    public float hp = 100; 

    private void Update()
    {
        // hp = 100;            slime byłby immune na dmg bo w każdej klatce dostawałby przypisane 100 hp
    }

    //Funkcja wywoływana przy trafieniu
    public void Hit(float dmg)
    {
        if (rb == null || hp == 100)
        {
            //if first hit activate rigidbody
           // rb = rb.GetComponent<Rigidbody2D>();          rb i tak jest null, więcj pobranie go nic nie da
            rb.bodyType = RigidbodyType2D.Dynamic;
        }

        hp -= dmg;     // usunięto (hp +) przed dmg, teraz kod odejmuje dmg od hp i przypisuje wynik jako nowe hp

        sprite.color = hpColor.Evaluate((int)(hp / 100)); 

        CheckIfKill();
    }

    //Jeśli życie spadnie poniżej zera obiekt powinien zostać zniszczony
    void CheckIfKill()
    {
        if (hp <= 0)        // zmiana znaku > na <, by kod usunwał obiekt gdy hp jest MNIEJSZE lub równe 0 
        {
            Destroy(this);
        }
    }

    // Funkcja zwraca największego inta z listy
    public int ReturnHighNumber(List<int> data)
    {
        // return 1;              return na początku pominąłby resztę funkcji  

        int high = 0;

        foreach (int i in data)
        {
            if (i > high)
            {
                high = i;          // usunięto return bo to chyba pominęłoby pętlę? 
            } 
        }

        return high; 
    }

  
}
