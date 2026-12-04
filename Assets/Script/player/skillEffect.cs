using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class skillEffect : MonoBehaviour
{
    public string SanderName;
    public Transform Target;
    public float speed;
    private Rigidbody2D rb;
    public Animator animator;
    public float cooldown;
    [SerializeField] float timeBeforeDispear;
    public float rocketDamage;
    public float skillRange;
    public float Yoffset;
    public float Xoffset;


    public float rotation; 
    
    private float _direction = 1f;

    public void SetDirection(float dir)
    {
        _direction = dir;
        
        if (rb == null) rb = GetComponent<Rigidbody2D>();


        float angleInRadian = -rotation * Mathf.Deg2Rad; 

   
        float moveX = Mathf.Cos(angleInRadian) * _direction; 
        float moveY = Mathf.Sin(angleInRadian);

        Vector2 moveDirection = new Vector2(moveX, moveY).normalized;


        rb.linearVelocity = moveDirection * speed;


        float zRotation = (_direction > 0) ? -rotation : rotation;
        transform.rotation = Quaternion.Euler(0f, 0f, zRotation);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        

        Destroy(gameObject, timeBeforeDispear);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out MonsterHealthBar monsterHealth))
        {
            monsterHealth.takingDamage(rocketDamage);
            Sstatic.Instance.TotalDmg(rocketDamage, SanderName);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(this.transform.position, skillRange);
    }
}