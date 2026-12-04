using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class swicherPoint : MonoBehaviour
{
    float currentTime;
    public int swicherPointCount;
    public float startingTime = 10f;

   // [SerializeField] Text countdownText;
   [SerializeField] Image cooldown;
   [SerializeField] TMP_Text swicherPointText;
    void Start()
    {
        currentTime = startingTime;
    }
    void Update()
    {
        //countdownText.text = currentTime.ToString("0");
        if (swicherPointCount < 4)
        {
            currentTime -= Time.deltaTime;
            timerRest();
            coolDown(currentTime,startingTime);
        }
        swicherPointText.text = swicherPointCount.ToString();
    }
    void coolDown(float currentTime,float startingTime)
    {

        cooldown.fillAmount = currentTime/startingTime;
    }
    public int getUseSwicherPoint()
    {
        swicherPointCount -= 1;
        return swicherPointCount;
    }
    void timerRest()
    {
        if (currentTime <= 0)
        {
            currentTime = 0;
            swicherPointCount += 1;
            currentTime = startingTime;
        }
    }
}

