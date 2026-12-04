using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine;

public class iciclebullet : MonoBehaviour
{
    [SerializeField]Rigidbody2D rb;
    [SerializeField] float offsetx;
    [SerializeField] float offsety;
    [SerializeField] float radius;
    [SerializeField] Collider2D hit;
    Animator animator;
    [SerializeField]LayerMask layerMask;
    void Awake()
    {
        animator = GetComponent<Animator>();
    }
    void Start()
    {
    }

   void OnTriggerEnter2D(Collider2D collision)
    {
        // เช็คว่า Object ที่กระสุนวิ่งไปชน (collision) อยู่ใน LayerMask ที่เราตั้งไว้หรือไม่
        if (((1 << collision.gameObject.layer) & layerMask) != 0)
        {
            
            // สั่งเล่นแอนิเมชัน
            if (animator != null)
            {
                animator.SetTrigger("hit");
            }

            // (แถม) ถ้าอยากให้กระสุนหยุดวิ่งตอนชน ให้เซ็ตความเร็วเป็น 0 ตรงนี้ได้เลยครับ
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
    }

    public void onAnimationend()
    {
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        float facingDir = Mathf.Sign(transform.localScale.x);
        Vector2 drawPosition = new Vector2(this.transform.position.x + (offsetx * facingDir), this.transform.position.y + offsety);
        Vector3 boxSize = new Vector3(2f, 0.5f, 1f);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(drawPosition, boxSize); 
    }

}
