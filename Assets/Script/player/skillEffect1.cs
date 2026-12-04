using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class skillEffect1 : MonoBehaviour
{
    public string SanderName;
 public float speed;
    private Rigidbody2D rb;
public Animator animator;
    public float rocketTime;
    public float rocketDamage;
    public float Yoffset;
    public float Xoffset;
    public float minus;
    // private GameObject greenParticles;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = (minus*transform.right) * speed;
        Destroy(gameObject,rocketTime);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
                if (collision.TryGetComponent(out MonsterHealthBar monsterHealth))
        {
            monsterHealth.takingDamage(rocketDamage);
            Sstatic.Instance.TotalDmg(rocketDamage,SanderName);
            
        }
    }

}
