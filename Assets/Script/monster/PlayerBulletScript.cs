using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBulletScript : MonoBehaviour
{
    public string SanderName;
    public float speed;
    public float dmg;
    public float timeleft;
    Rigidbody2D bulletRB;
    

    
    public LayerMask destroyMask;
    public HealthManager healthManager;


    public void StartGoing(float directionX)
    {
        bulletRB = GetComponent<Rigidbody2D>();
        

        bulletRB.linearVelocity = new Vector2(directionX * speed, 0);
        

        Destroy(this.gameObject, timeleft);    
    }

    private void OnTriggerEnter2D(Collider2D other) 
    {

        if (other.CompareTag("Enemy"))
        {
            if (other.TryGetComponent(out MonsterHealthBar monsterHealth))
            {
                monsterHealth.takingDamage(dmg);
                Sstatic.Instance.TotalDmg(dmg, SanderName);
            }
        }
    
        if (Physics2D.OverlapCircle(this.transform.position, 0.2f, destroyMask))
        {
            Destroy(this.gameObject);
        }
    }
}