using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField]private PlayerStatus playerStatus;
    private float horizontal;
    [SerializeField] public float speed = 8f;
    public float jumpPower = 15f;
    private bool isFacingRight = true;
    [SerializeField] private Transform visualRoot;
    public bool IsFacingRight => isFacingRight;
      
    [SerializeField]private isGrounded IsGrounded;
    [SerializeField]private CurrentState State;

    [SerializeField] private Rigidbody2D rb;
    public Animator playerMoveentAnimation;
    [SerializeField] 
    float baseScaleX;
    public Transform GetVisualRoot() => visualRoot;
    void Start()
    {
        playerStatus = GetComponent<PlayerStatus>();
        visualRoot = GetComponent<Transform>();
        IsGrounded= GetComponent<isGrounded>();
        baseScaleX = Mathf.Abs(visualRoot.localScale.x);
        State = GetComponent<CurrentState>();
    }
    void Update()
    {
    speed = playerStatus.walkspeed;
        switch (State.botPlayerState)
    {
        case BotPlayerState.Idle:
//            IdleState();
            break;

        case BotPlayerState.ready:
            //ReadyState();
            break;

        case BotPlayerState.moving:
         //   MovingState();
            break;

        case BotPlayerState.attacking:
          //  AttackingState();
            break;

        case BotPlayerState.playingcharecter:
            PlayingCharacterState();
            break;
    }
      
    }

    private void PlayingCharacterState()
    {
          if (Input.GetAxis("Horizontal") != 0)
        {
            playerMoveentAnimation.SetBool("walking", true);
            horizontal = Input.GetAxis("Horizontal");

        }
        else
        {
            playerMoveentAnimation.SetBool("walking", false);
            horizontal = 0;
        }
        Flip();

        if (Input.GetKeyDown(KeyCode.Space) == true && IsGrounded.IsGrounded)
        {
            
            playerMoveentAnimation.SetBool("jump", IsGrounded.IsGrounded);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            if (IsGrounded.isPlatformAboveHead)
            {
                 Collider2D platformCollider = IsGrounded.hitplatform;
                 if (platformCollider != null)
        {

            StartCoroutine(DisablePlatformCoroutine(platformCollider));
        }
            }
            
        }
         playerMoveentAnimation.SetBool("jump", !IsGrounded.IsGrounded);
        if (Input.GetKeyDown(KeyCode.S))
        {
    if (IsGrounded.isGroundedOnPlatform)
    {
 playerMoveentAnimation.SetBool("jump",IsGrounded.IsGrounded);
        Collider2D platformCollider = IsGrounded.hitground;

        if (platformCollider != null)
        {

            StartCoroutine(DisablePlatformCoroutine(platformCollider));
        }
        else
        {
        playerMoveentAnimation.SetBool("jump",false); 
        }

    }
}

    }

    private void AttackingState()
    {
        throw new NotImplementedException();
    }

    private void MovingState()
    {
        throw new NotImplementedException();
    }

    private void IdleState()
    {
        throw new NotImplementedException();
    }

    void FixedUpdate()
    {
        switch (this.State.botPlayerState){
        case BotPlayerState.playingcharecter:
           rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);
            break;
        }
        
    }
    private void Flip()
{
    if (isFacingRight && horizontal < 0f || !isFacingRight && horizontal > 0f)
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = visualRoot.localScale;
        scale.x = Mathf.Abs(scale.x) * (isFacingRight ? 1 : -1);
        visualRoot.localScale = scale;
    }
}
private System.Collections.IEnumerator DisablePlatformCoroutine(Collider2D platformCol)
{
    platformCol.enabled = false;          
    yield return new WaitForSeconds(0.5f); 
    platformCol.enabled = true;          
}
}
