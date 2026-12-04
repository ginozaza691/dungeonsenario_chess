using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Donotdestroy : MonoBehaviour
{
    private static GameObject[] persitanceObject = new GameObject[100];
    public int objectIndex;   
    void Awake()
    {
        if(persitanceObject[objectIndex] == null)
        {
            persitanceObject[objectIndex] = gameObject;
           DontDestroyOnLoad(gameObject); 
        }
        else if(persitanceObject[objectIndex] != gameObject)
        {
            Destroy(gameObject);
        }
       
    }
}
