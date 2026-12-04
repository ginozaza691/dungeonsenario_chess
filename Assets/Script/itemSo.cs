using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class itemSo : ScriptableObject
{
    public string itemName;
    public statToChange tatToChange = new statToChange();
    public float amontTochangestat;

    public bool UseItem()
    {
        if (tatToChange == statToChange.Damage)
        {
            Debug.Log("damge increacedfaeecaec");
        }
        if (tatToChange == statToChange.Defense)
        {
            Debug.Log("def increacedfaeecaec");
        }
        if (tatToChange == statToChange.Health)
        {
            Debug.Log("health increacedfaeecaec");
        }
        if (tatToChange == statToChange.Black)
        {
            Debug.Log("black increacedfaeecaec");
        }
        return false;
    }





    public enum statToChange
    {
        Damage,
        Health,
        Defense,
        Black
    };
}
