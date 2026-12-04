using UnityEngine;

public class BulletScript : MonoBehaviour
{
    [Header("ตั้งค่ากระสุน")]
    public float speed = 5f;           
    public float rotateSpeed = 200f; 
    public float lifeTime = 5f;  
    public float damage;     
    

    public Transform Target;          

    private bool isGoing = false;
    private Rigidbody2D rb;

    void Awake()
    {
   
        rb = GetComponent<Rigidbody2D>();
    }

   
    public void StartGoing()
    {
        isGoing = true;
        

        Destroy(gameObject, lifeTime);
    }

    void FixedUpdate()
    {
  
        if (!isGoing || Target == null) return;

        Vector2 direction = (Vector2)Target.position - rb.position;
        direction.Normalize();

        float rotateAmount = Vector3.Cross(direction, transform.right).z;
        rb.angularVelocity = -rotateAmount * rotateSpeed;

        rb.linearVelocity = transform.right * speed;
    }

    
    void OnTriggerEnter2D(Collider2D hitInfo)
    {

        if (hitInfo.CompareTag("Enemy")) return;


        if (hitInfo.CompareTag("Player"))
        {
            hitInfo.GetComponent<HealthManager>().takingDamage(damage);
            hitInfo.GetComponent<playerAutoplay>().TakeStun(0.1f,0f,hitInfo.transform.position);

            Destroy(gameObject);
        }

        else if (hitInfo.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}