using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class sameSize : MonoBehaviour
{
    public RectTransform uiElementRectTransform;
    public RectTransform uiElementRectTransform2;

private void Update() {
    HealthBarUpdate();

}
    void HealthBarUpdate()
    {
        if (uiElementRectTransform != null)
        {
        uiElementRectTransform2.sizeDelta = new Vector2(uiElementRectTransform.rect.width,uiElementRectTransform2.rect.height);
        }
    
}
}
