using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class closedestab : MonoBehaviour,IPointerClickHandler
{
[SerializeField] inspectDes inspectDes;

    public void OnPointerClick(PointerEventData eventData)
    {
        inspectDes.leftclick();
    }
}
