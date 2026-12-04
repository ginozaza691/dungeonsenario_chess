using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class isGrounded : MonoBehaviour
{
    [Header("Status")]
    public bool IsGrounded;
    public bool isGroundedOnPlatform; // สำหรับเช็คว่าเท้าเหยียบแพลตฟอร์มอยู่
    public bool isPlatformAboveHead;  // สำหรับเช็คว่าหัวติดแพลตฟอร์มข้างบน

    [Header("Check Points")]
    [SerializeField] private GameObject groundCheck; // จุดปลายเท้า
    [SerializeField] private GameObject headCheck;   // 🌟 แนะนำให้สร้าง Empty Object ว่างๆ ไปวางไว้บนหัวตัวละคร แล้วลากมาใส่ช่องนี้ครับ

    [Header("Settings")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float radius = 0.2f;
   public  Collider2D hitground;
    public Collider2D hitplatform;

    void FixedUpdate()
    {
        IsGroundedCheck();
        IsUperHeadCheck();
    }

    public void IsGroundedCheck()
    {
        // ใช้ตัวแปร Local (Collider2D) เพื่อไม่ให้ชนกับอันอื่น
        hitground = Physics2D.OverlapCircle(groundCheck.transform.position, radius, groundLayer);
        
        if (hitground != null)
        {
            IsGrounded = true;
            // ใช้ CompareTag จะประหยัดทรัพยากรเครื่องมากกว่า == "platform"
            isGroundedOnPlatform = hitground.CompareTag("platform"); 
        }
        else
        {
            IsGrounded = false;
            isGroundedOnPlatform = false;
        }
    }

    public void IsUperHeadCheck()
    {
        // 🌟 ป้องกันพัง เผื่อลืมใส่ headCheck ใน Inspector
        if (headCheck == null) return; 

        hitplatform = Physics2D.OverlapCircle(headCheck.transform.position, radius, groundLayer);
        
        if (hitplatform != null)
        {
            isPlatformAboveHead = hitplatform.CompareTag("platform");
        }
        else
        {
            isPlatformAboveHead = false;
        }
    }

    // วาดเส้นสีแดงให้เห็นภาพในหน้า Scene
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.75f, 0.0f, 0.0f, 0.75f);

        if (groundCheck != null)
        {
            Gizmos.DrawSphere(groundCheck.transform.position, radius);
        }

        if (headCheck != null)
        {
            // วงกลมเช็คหัวจะเป็นสีน้ำเงิน จะได้แยกออกง่ายๆ
            Gizmos.color = new Color(0.0f, 0.0f, 0.75f, 0.75f);
            Gizmos.DrawSphere(headCheck.transform.position, radius);
        }
    }
}