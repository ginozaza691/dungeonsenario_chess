using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum itemType
{
    Usable,
    Resource,
    None
}
[CreateAssetMenu]
public class itemSO : ScriptableObject
{
    [SerializeField] private string iitemName;
    [SerializeField] private int iitemQuatity;
    [SerializeField] private Sprite spriteItem;
    [TextArea]
    [SerializeField] private string itemDescrition;
    public Itemtype itemtype;

    private inventoryManager im;
    void Start()
    {
        im = GameObject.Find("inventory").GetComponent<inventoryManager>();
    }
    public void dropItem()
    {
            int leftOverItem = im.appItem(iitemName, iitemQuatity, spriteItem,itemDescrition,itemtype);
            if (leftOverItem <= 0)
            { 
            }
            else
            {
                iitemQuatity = leftOverItem;
            }
    }
}
