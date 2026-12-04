using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public enum Stateplayer
{
    Idle,
    moving,
    attacking
}

public class playerSwich : MonoBehaviour
{

    public Transform allplayer;
    string sceneName;
    public List<GameObject> partyMembers = new List<GameObject>();
    public Transform CurrentLeader 
    {
        get 
        {
            if (partyMembers != null && partyMembers.Count > 0 && leaderIndex < partyMembers.Count)
            {
                return partyMembers[leaderIndex].transform;
            }
            return null; 
        }
    }
    public int leaderIndex;
   [SerializeField] public Transform cameraTarget;
    public Cinemachine.CinemachineVirtualCamera Target1;
    public GameObject player;
    public GameObject player1;
    public GameObject player2;
    public GameObject player3;
    public playerAttack playerAttack, playerAttack1, playerAttack2, playerAttack3;
    public Transform playerTranform,playerTranform1,playerTranform2,playerTranform3;
    public PlayerMovement playerMovement,playerMovement1,playerMovement2,playerMovement3;
    public static playerSwich Instance;

    [SerializeField]public int countplayer;

    public bool playerActive = true;
    public bool player1Active = false;
    public bool player2Active = false;
    public bool player3Active = false;
    void Awake()
    {
        sceneName = SceneManager.GetActiveScene().name;
        Instance = this;
    }

    void Start() 
    {
        allplayer = GameObject.Find("allPlayer").GetComponent<Transform>();
        if (allplayer)
        {
         foreach(Transform child in allplayer)
            {
                partyMembers.Add(child.gameObject);
            }   
        }
        
        countplayer = partyMembers.Count;

        if (countplayer > 0)
        {
            player = partyMembers[0];
            player.AddComponent<LeaderPositionHistory>();
            playerMovement = player.GetComponent<PlayerMovement>();
            playerAttack = player.GetComponent<playerAttack>();
            playerTranform = player.GetComponent<Transform>();
            if(sceneName != "headQuater" )
        {
            cameraTarget = CurrentLeader;
            Target1.Follow = cameraTarget;
        }
            SetLeader(CurrentLeader); 
        }

        // 🛡️ ดึงค่าตัวที่ 2 - เช็คก่อนว่ามีอย่างน้อย 2 ตัว
        if (countplayer > 1)
        {
            player1 = partyMembers[1];
            playerMovement1 = player1.GetComponent<PlayerMovement>();
            playerAttack1 = player1.GetComponent<playerAttack>();
            playerTranform1 = player1.GetComponent<Transform>();
        }

        // 🛡️ ดึงค่าตัวที่ 3 - เช็คก่อนว่ามีอย่างน้อย 3 ตัว
        if (countplayer > 2)
        {
            player2 = partyMembers[2];
            playerMovement2 = player2.GetComponent<PlayerMovement>();
            playerAttack2 = player2.GetComponent<playerAttack>();
            playerTranform2 = player2.GetComponent<Transform>();
        }

        // 🛡️ ดึงค่าตัวที่ 4 - เช็คก่อนว่ามี 4 ตัวครบ
        if (countplayer > 3)
        {
            player3 = partyMembers[3];
            playerMovement3 = player3.GetComponent<PlayerMovement>();
            playerAttack3 = player3.GetComponent<playerAttack>();
            playerTranform3 = player3.GetComponent<Transform>();
        }
    }
    void Update()
    {
        HealthPotionManager.Instance.healthBarUpdate();
        keboradcheck();

        // 🌟 1. สร้างตัวแปรนับจำนวนคนตาย โดยให้เริ่มนับจาก 0 ใหม่ทุกเฟรม
        int currentDeadCount = 0;

        foreach (Transform child in allplayer)
        {
            // ใช้ TryGetComponent เพื่อความปลอดภัย เผื่อมี Object แปลกปลอมหลงเข้ามา
            if (child.TryGetComponent(out HealthManager healthManager))
            {
                if (healthManager.death == true)
                {
                    currentDeadCount++; // ถ้านอนตายอยู่ ให้นับเพิ่ม 1
                }
            }
        }

        string currentScene = SceneManager.GetActiveScene().name;

// 🌟 เช็คว่าตัวละครตายหมดหรือยัง
if (currentDeadCount >= countplayer && countplayer > 0)
{
    if (currentScene == "level1")
    {
        level1_1State.Instance.currentState = level1_1State_.End;
    }
    else if (currentScene == "level2")
    {
        level2State.Instance.currentState = level2State_.end;
    }
    else if (currentScene == "level3")
    {
        level3State.Instance.currentState3 = level3State_ds.end3;
    }
    else if (currentScene == "level4")
    {
        level4.Instance.CurrentState = level4_.End;
    }
}}
        
   // เปลี่ยนจาก void เป็น bool เพื่อให้มันตอบกลับมาว่าสลับสำเร็จไหม
    public bool playerSwicth()
    {
        if (playerActive == false && countplayer >= 1 && playerMovement.enabled != false)
        {
            playerActive = true;
            player1Active = false;
            player2Active = false;
            player3Active = false;


            return true; // <--- เพิ่มตรงนี้: บอกว่าสลับสำเร็จ!
        }
        return false; // <--- เพิ่มตรงนี้: ถ้าเงื่อนไขไม่ผ่าน บอกว่าสลับไม่สำเร็จ!
    }

    public bool player1Swicth()
    {
        if (player1Active == false && countplayer >= 2 && playerMovement1.enabled != false)
        {
            playerActive = false;
            player1Active = true;
            player2Active = false;
            player3Active = false;

 
            return true;
        }
        return false;
    }

    public bool player2Swicth()
    {
        if (player2Active == false && countplayer >= 3 && playerMovement2.enabled != false)
        {
            playerActive = false;
            player1Active = false;
            player2Active = true;
            player3Active = false;



            return true;
        }
        return false;
    }

    public bool player3Swicth()
    {
        if (player3Active == false && countplayer >= 4 && playerMovement3.enabled != false)
        {
            playerActive = false;
            player1Active = false;
            player2Active = false;
            player3Active = true;



            return true;
        }
        return false;
    }    

    public void SwitchLeader(int newIndex)
    {
        if (newIndex < 0 || newIndex >= partyMembers.Count)
            return;

        // เปลี่ยน Index ก่อน
        leaderIndex = newIndex;
        Transform newLeader = CurrentLeader;

        // อัปเดตกล้องให้ตามตัวใหม่
        cameraTarget = newLeader;
        if (Target1 != null)
        {
            Target1.Follow = cameraTarget;
        }

        // จัดการลอจิก AI และประวัติการเดิน
        SetLeader(newLeader);
    }

    void SetLeader(Transform newLeader)
    {
        // ลบ history ของตัวเก่าทั้งหมด 
        foreach (var m in partyMembers)
        {
            var h = m.GetComponent<LeaderPositionHistory>();
            if (h != null)
                Destroy(h);

            // ปิดการเล่นออโต้ (ตั้งให้ตัวเองไม่ใช่ Leader)
            var auto = m.GetComponent<playerAutoplay>();
            if (auto != null)
                auto.isLeader = false;
        }

        // เพิ่ม history ให้ตัวผู้นำคนใหม่
        newLeader.gameObject.AddComponent<LeaderPositionHistory>();

        // เปิดให้ผู้เล่นบังคับ (ตั้งให้เป็น Leader)
        var leaderAuto = newLeader.GetComponent<playerAutoplay>();
        if (leaderAuto != null)
            leaderAuto.isLeader = true;
    }

    private void keboradcheck()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            if (playerSwicth()) SwitchLeader(0);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            if (player1Swicth()) SwitchLeader(1);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            if (player2Swicth()) SwitchLeader(2);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            if (player3Swicth()) SwitchLeader(3);
        }
    }}
