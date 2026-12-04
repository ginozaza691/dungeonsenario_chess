using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class firewave1 : MonoBehaviour
{
    public string SanderName;
    [SerializeField] skillEffect skillEffect_;
    public Transform piwpiwShootingPoint;
    public GameObject bulletPrefab;
    public GameObject bulletPrefab1;
    public float Yoffset;
    public float Xoffset;
    void Start()
    {
        skillEffect_ = GetComponent<skillEffect>(); 
        SanderName = skillEffect_.SanderName;
        Yoffset = bulletPrefab.GetComponent<skillEffect1>().Yoffset;
        Xoffset = bulletPrefab.GetComponent <skillEffect1>().Xoffset;
        useskill();
    }
    public void useskill()
    {
   GameObject  fire1 =  Instantiate(bulletPrefab,new Vector3(piwpiwShootingPoint.position.x+Xoffset,piwpiwShootingPoint.position.y+Yoffset,piwpiwShootingPoint.position.z), transform.rotation);
    GameObject fire2 = Instantiate(bulletPrefab1,new Vector3(piwpiwShootingPoint.position.x+Xoffset,piwpiwShootingPoint.position.y+Yoffset,piwpiwShootingPoint.position.z), transform.rotation);
     skillEffect1 fire11 = fire1.GetComponent<skillEffect1>();
     skillEffect1 fire22 = fire2.GetComponent<skillEffect1>();
if (fire11 != null)
    {
        fire11.SanderName = SanderName;
    }
    if (fire22 != null)
    {
        fire22.SanderName = SanderName;
    }
    }
    }