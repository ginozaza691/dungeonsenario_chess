using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class levelEnd : MonoBehaviour
{
    public static levelEnd Instance;
    
    [Header("INFO")]
    public int GotMoney;
    public float TotalDmg;
    public float[] dmgbyplayer;
    public string[] playerName;
    public float Timeer;
    
    [Header("UI")]
    [SerializeField]GameObject ENDUI; 
    [SerializeField] TMP_Text GotMoneyUI;
    [SerializeField] TMP_Text TotalDmgUI;
    [SerializeField] TMP_Text Name1, Name2, Name3, Name4;
    [SerializeField] TMP_Text dmgbyplayer1, dmgbyplayer2, dmgbyplayer3, dmgbyplayer4,timemer;

    private void Awake() 
    {
        Instance = this;
        
    }
    public void SortAndDisplayLeaderboard(int GotMoney)
    {
        Timeer = Time.timeSinceLevelLoad;
        
        // 🌟 1. หาจำนวนคนในปาร์ตี้จริงๆ ก่อน
        int partyCount = playerSwich.Instance.partyMembers.Count;

        // 🌟 2. กำหนดขนาด Array ตามจำนวนคนที่มี (ป้องกันการนำค่าว่างไป Sort)
        dmgbyplayer = new float[partyCount];
        playerName = new string[partyCount];

        // 🌟 3. ใช้ Loop ดึงค่าเฉพาะคนที่มีอยู่
        for (int i = 0; i < partyCount; i++)
        {
            dmgbyplayer[i] = Sstatic.Instance.totalDmg[i];
            playerName[i] = playerSwich.Instance.partyMembers[i].GetComponent<PlayerStatus>().Name;
        }

        ENDUI.SetActive(true);
        this.GotMoney = GotMoney;
        TotalDmg = 0;
        DisplayTime();

        // คำนวณดาเมจรวม
        foreach (float dmg in dmgbyplayer)
        {
            TotalDmg += dmg;
        }

        // 🌟 4. จัดเรียงข้อมูล (ทำเมื่อมีคนในทีมมากกว่า 0)
        if (partyCount > 0)
        {
            Array.Sort(dmgbyplayer, playerName);
            Array.Reverse(dmgbyplayer);
            Array.Reverse(playerName);
        }

        // 🌟 5. รีเซ็ต UI ให้ว่างไว้ก่อน (เผื่อรอบก่อนหน้ามี 4 คน รอบนี้มี 2 คน ข้อความเก่าจะได้ไม่ค้าง)
        if (Name1) Name1.text = "-"; if (dmgbyplayer1) dmgbyplayer1.text = "-";
        if (Name2) Name2.text = "-"; if (dmgbyplayer2) dmgbyplayer2.text = "-";
        if (Name3) Name3.text = "-"; if (dmgbyplayer3) dmgbyplayer3.text = "-";
        if (Name4) Name4.text = "-"; if (dmgbyplayer4) dmgbyplayer4.text = "-";

        // 🌟 6. แสดงผลตามจำนวนคนที่มี (ตัวแปรที่ถูก Sort มาแล้ว)
        if (partyCount > 0) { Name1.text = playerName[0]; dmgbyplayer1.text = dmgbyplayer[0].ToString(); }
        if (partyCount > 1) { Name2.text = playerName[1]; dmgbyplayer2.text = dmgbyplayer[1].ToString(); }
        if (partyCount > 2) { Name3.text = playerName[2]; dmgbyplayer3.text = dmgbyplayer[2].ToString(); }
        if (partyCount > 3) { Name4.text = playerName[3]; dmgbyplayer4.text = dmgbyplayer[3].ToString(); }

        if (GotMoneyUI != null) GotMoneyUI.text = "Total Money: +" + GotMoney;
        if (TotalDmgUI != null) TotalDmgUI.text = "Total Damage: " + TotalDmg;
    }    
    public void DisplayTime()
    {
        int hours = Mathf.FloorToInt(Timeer / 3600);
        int minutes = Mathf.FloorToInt((Timeer % 3600) / 60); // แก้ตรงนี้
        int seconds = Mathf.FloorToInt(Timeer % 60);

        string formattedTime = string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds); // เปลี่ยน . เป็น : จะดูเป็นเวลามากขึ้นครับ
        timemer.text = formattedTime;
    }
 // จำเป็นต้องใช้เพื่อจัดการกับด่าน (Scene)



    // ฟังก์ชันสำหรับเริ่มด่านใหม่
    public void RestartLevel()
    {
        // โหลด Scene ปัจจุบันที่กำลังเล่นอยู่ขึ้นมาใหม่
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // ฟังก์ชันสำหรับกดออกจากเกม
    public void ExitGame()
    {
        Debug.Log("ออกจากเกมแล้ว!"); // แสดงข้อความใน Console เพื่อให้รู้ว่าปุ่มทำงานตอนทดสอบใน Editor
        
        // คำสั่งปิดโปรแกรม
        Application.Quit(); 
    }

}