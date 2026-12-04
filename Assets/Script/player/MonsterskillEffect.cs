using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterskillEffect : MonoBehaviour
{
public EnemyFollowPlayer enemyFollowPlayer_;
public string SanderName;
public Transform Target;
 public float speed;
    private Rigidbody2D rb;
public Animator animator;
    public float rocketTime;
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
        rb.linearVelocity = new Vector2(speed * _direction, rb.linearVelocity.y);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        this.transform.Rotate(rotation, 0f, 0f);
        rb.linearVelocity = new Vector2(speed * _direction, rb.linearVelocity.y);
        Destroy(gameObject, timeBeforeDispear);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out MonsterHealthBar monsterHealth))
        {
            monsterHealth.takingDamage(rocketDamage);
            Sstatic.Instance.TotalDmg(rocketDamage,SanderName);
        }
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(this.transform.position, skillRange);
    }
}
