using System.Reflection.Emit;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using Pathfinding;
using System;
using UnityEngine.Analytics;

public class playerAutoplay : MonoBehaviour
{
    private float stunTimer = 0f;
    [SerializeField]private PlayerStatus playerStatus;
    [SerializeField]float startWalkBuffer = 0.5f;
playerAttack PlayerAttack;
[SerializeField]private CurrentState State;
public Animator animator;
public int followIndex = 10;
LeaderPositionHistory leaderHistory;
public float speed;
bool lastLeaderJump;
[SerializeField] private Transform visualRoot;
public float fireRate;
public float nextFireTime;
public Transform target;
public GameObject srd;
[SerializeField] public Rigidbody2D rb;
public float lineofsite;
public bool isLeader;
public float AttackRange;
public GameObject bullet;
public GameObject bulletParent;
public playerSwich playerSwich;
public float jumpPower;
public float forwardJumpBoost;
isGrounded IsGrounded_;
float baseScaleX; 
public bool IsFacingRight => visualRoot.localScale.x > 0;
[SerializeField] private Transform groundCheck;
[SerializeField] private Transform groundAheadCheck;
[SerializeField] private LayerMask groundLayer;
[SerializeField] float offsetX = 0.6f;
[SerializeField] float stopDistance = 0.2f;
[SerializeField] AIPath aIPath;

private bool isAIPathPaused = false;
public float moveDir;
[SerializeField] TargetFinder targetFinder;
public Transform GetVisualRoot() => visualRoot;
void Start()
{
    playerStatus = GetComponent<PlayerStatus>();
    playerSwich = GameObject.Find("playerSwitcher").GetComponent<playerSwich>();
    IsGrounded_ = GetComponent<isGrounded>();
    baseScaleX = Mathf.Abs(transform.localScale.x);
    PlayerAttack = GetComponent<playerAttack>();
    aIPath = GetComponentInChildren<AIPath>();
    State = GetComponent<CurrentState>();
    aIPath.maxSpeed = speed;
   rb.freezeRotation = true;
   if(PlayerAttack.bullet){
   nextFireTime = PlayerAttack.meleeSpeed;
   fireRate = PlayerAttack.meleeSpeed;
   bullet = PlayerAttack.bullet.bullet;
   bulletParent = PlayerAttack.piwpiwpoint.transform.gameObject;}
}
    void FixedUpdate()
{

    switch (State.botPlayerState)
    {
        case BotPlayerState.Idle:
            IdleState();
            break;

        case BotPlayerState.ready:
            //ReadyState();
            break;

        case BotPlayerState.moving:
            MovingState();
            break;

        case BotPlayerState.attacking:
            AttackingState();
            break;

        case BotPlayerState.playingcharecter:
            PlayingCharacterState();
            break;
        case BotPlayerState.Stunned:
            StunnedState();
            break;
            }
    }

    private void StunnedState()
    {
        aIPath.enabled = false;
    }

    void Update()
{
speed = playerStatus.walkspeed;
        if (Input.GetKeyDown(KeyCode.S) && IsGrounded_.isPlatformAboveHead)
        {
            Transform leader = playerSwich.CurrentLeader;
            TeleportToTarget(leader.position);
        }
if (outOfRange())
    {
        Transform leader = playerSwich.CurrentLeader;
        TeleportToTarget(leader.position);
    }
}
public bool outOfRange()
    {
        if (isLeader || playerSwich == null) return false;

    Transform leader = playerSwich.CurrentLeader;
    if (leader == null) return false;
        float distanceToLeader = Vector2.Distance(transform.position, leader.position);
       return(distanceToLeader > lineofsite);
    }
public void TeleportToTarget(Vector3 targetPos)
{

    rb.linearVelocity = Vector2.zero;
    

    transform.position = targetPos;

    if (aIPath != null)
    {
        aIPath.Teleport(targetPos);
    }
    if (leaderHistory != null)
    {
        leaderHistory.frames.Clear();
    }
}

    private void PlayingCharacterState()
    {
        aIPath.enabled = false;
    }

    private void AttackingState()
{
if (targetFinder.Target == null) return;
target = targetFinder.Target.transform;
    float dir = target.position.x - rb.position.x;
    aIPath.enabled = true;
    moveDir = Mathf.Sign(dir); 
    float dist = Mathf.Abs(dir);
    LookAtTarget(); 
    if (PlayerAttack != null)
    {
        PlayerAttack.attack(PlayerAttack.attkanimator, PlayerAttack.meleeSpeed);
        if(PlayerAttack.skilluse.CanUseSkill())
       {
       PlayerAttack.skill(PlayerAttack.attkanimator,buffType.normalAttack);
       PlayerAttack.skilluse.useskill();
       }
        if (PlayerAttack.canuseUltimate())
        {
        PlayerAttack.ultimate(PlayerAttack.attkanimator,PlayerAttack.ultimatedmg,buffType.normalAttack);
        PlayerAttack.skilluse.useUltimate();
        }
    if(bullet != null && bulletParent != null){
            if (dist <= AttackRange && Time.time > nextFireTime && dist < lineofsite)
            {
                Fire();
            }
        }
    }
}
private void Fire()
    {
        PlayerAttack.fire(moveDir);
        nextFireTime = Time.time + fireRate;
    }
private void MovingState()
    {
        if (targetFinder.Target == null)
        {
            State.botPlayerState = BotPlayerState.Idle;
            animator.SetBool("walking", false);
            return;
        }

        target = targetFinder.Target.transform;

        float diffX = target.position.x - transform.position.x;
        float diffY = target.position.y - transform.position.y;
        
        float distX = Mathf.Abs(diffX);
        float distY = Mathf.Abs(diffY);
        float totalDist = Vector2.Distance(transform.position, target.position);

        LookAtTarget();


        if (!isAIPathPaused)
        {
            aIPath.enabled = true;
            aIPath.destination = target.position;
        }

        if (totalDist <= AttackRange)
        {
            animator.SetBool("walking", false);
            State.botPlayerState = BotPlayerState.attacking;
        }
        else
        {
            bool isWalking = animator.GetBool("walking");
            if (!isWalking && totalDist > AttackRange + 0.2f)
            {
                animator.SetBool("walking", true);
            }
        }

        bool shouldJump = IsGrounded() && IsLedgeAhead();
        

        if ((shouldJump || diffY > 1.5f) && IsGrounded() && !isAIPathPaused) 
        {
            StartCoroutine(PauseAIPathRoutine(1.2f)); 
            Jump(Mathf.Sign(diffX));
        }
    }



    
    bool IsLedgeAhead()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            groundAheadCheck.position,
            Vector2.down,
            0.2f,
            groundLayer
        );

        return !hit;
    }

    void Jump(float dir)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

        rb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
        rb.AddForce(Vector2.right * dir * forwardJumpBoost, ForceMode2D.Impulse);
    }


 
    bool IsGrounded()
    {
        if(Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer))
        {
            if (!isAIPathPaused && State.botPlayerState == BotPlayerState.moving)
            {
                aIPath.enabled = true;
            }
            return true;
        }
        else
        {
            return false;
        }
    }
public void SetFacing(bool faceRight)
{

    transform.localScale = new Vector3(
        faceRight ? baseScaleX : -baseScaleX,
        transform.localScale.y,
        transform.localScale.z
    );
}


   
    void OnDrawGizmos()
    {
        if (groundAheadCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(groundAheadCheck.position,groundAheadCheck.position);

            
        }
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(this.transform.position,AttackRange);
    }

    
    void FlipCheckPoint(float dir) 
    { 
        Vector3 pos = groundAheadCheck.localPosition; pos.x = Mathf.Abs(offsetX) * Mathf.Sign(dir); 
        groundAheadCheck.localPosition = pos; 
    }
void IdleState()
{
    aIPath.enabled = false;
    if (isLeader || playerSwich == null) return;

    Transform leader = playerSwich.CurrentLeader;
    if (leader == null) return;

    leaderHistory = leader.GetComponent<LeaderPositionHistory>();
    if (leaderHistory == null || leaderHistory.frames.Count <= followIndex) return;

    LeaderFrame frame = leaderHistory.frames[followIndex];
    Vector2 followPos = frame.position;

   
    float dirX = followPos.x - rb.position.x;
    float dist = Mathf.Abs(dirX);
    float moveDir = Mathf.Sign(dirX);

    bool faceRight = frame.faceRight;


    if (State.Target != null)
    {

        faceRight = (State.Target.transform.position.x - rb.position.x) > 0;
    }
    else if (dist > stopDistance)
    {

        faceRight = dirX > 0;
    }


    SetFacing(faceRight);
    FlipCheckPoint(faceRight ? 1 : -1);


    if (dist > stopDistance && IsGrounded())
    {
 
        rb.linearVelocity = new Vector2(moveDir * speed, rb.linearVelocity.y);
    }
    else if (IsGrounded())
    {

        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }


    if (Vector2.Distance(transform.position, followPos) > lineofsite) 
    {
        rb.MovePosition(followPos);
    }


    if (frame.isJumping && !lastLeaderJump && IsGrounded())
    {
        Jump(moveDir);
    }


    animator.SetBool("jump", !IsGrounded());
    

    bool currentWalkingState = animator.GetBool("walking");

    if (currentWalkingState)
    {

        if (dist <= stopDistance)
        {
            currentWalkingState = false;
        }
    }
    else
    {

        
        if (dist > stopDistance + startWalkBuffer)
        {
            currentWalkingState = true;
        }
    }


    if (currentWalkingState && IsGrounded())
    {
        rb.linearVelocity = new Vector2(moveDir * speed, rb.linearVelocity.y);
    }
    else if (IsGrounded())
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }


    animator.SetBool("walking", currentWalkingState);
    lastLeaderJump = frame.isJumping;
}
private void LookAtTarget()
{
    if (target == null) return;
    bool targetIsRight = target.position.x > transform.position.x;
    SetFacing(targetIsRight);
}

    private IEnumerator PauseAIPathRoutine(float time)
    {
        isAIPathPaused = true;
        aIPath.enabled = false;  
        yield return new WaitForSeconds(time); 
        isAIPathPaused = false;   
    }

public void TakeStun(float duration, float knockbackForce, Vector2 attackerPosition)
{

    State.botPlayerState = BotPlayerState.Stunned;
    stunTimer = duration;

   
    if (aIPath != null) aIPath.enabled = false;


    if (rb != null)
    {
        rb.linearVelocity = Vector2.zero;
        Vector2 knockbackDir = ((Vector2)transform.position - attackerPosition).normalized;
  
        rb.AddForce(new Vector2(knockbackDir.x, 0.1f).normalized * knockbackForce, ForceMode2D.Impulse);
    }


    if (animator != null)
    {
        animator.SetTrigger("Hurt");
        animator.SetBool("isStunned", true);
    }
}


private void Stunned()
{

    stunTimer -= Time.deltaTime;

   
    if (stunTimer <= 0f)
    {
   
        if (animator != null) animator.SetBool("isStunned", false);

        if (aIPath != null) aIPath.enabled = true;


        State.botPlayerState = BotPlayerState.Idle; 
    }
}
}
