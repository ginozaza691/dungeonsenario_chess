using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
public class inspectDes : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] bool desactive = false;
    public GameObject descritionCanvas;
    public void OnPointerClick(PointerEventData eventData)
    {
        leftclick();
    }
    public void leftclick()
    {
        if (desactive == false)
        {
            descritionCanvas.SetActive(true);
            desactive = true;
        }
        else if(desactive == true)
        {
            descritionCanvas.SetActive(false);
            desactive = false;
        }  
    }
}
