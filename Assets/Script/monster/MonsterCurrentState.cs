using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public enum MonsterBotPlayerState
{
    Idle,
    ready,
    moving,
    attacking
    }

public class MonsterCurrentState : MonoBehaviour
{
   //[SerializeField] AIPath aIPath;
   [SerializeField] EnemyFollowPlayer enemyFollowPlayer;
    [SerializeField] public MonsterBotPlayerState monsterBotPlayerState;
    public GameObject Target;
    [SerializeField] MonsterTargetFinder TargetFinder;
    void Start()
    {
        TargetFinder = GetComponent<MonsterTargetFinder>();
        enemyFollowPlayer = GetComponent<EnemyFollowPlayer>();
    }
    void Update()
    {
        Target = TargetFinder.Target;
        
    if (Target != null)
    {
        float distance = Mathf.Abs(Target.transform.position.x - enemyFollowPlayer.rb.position.x);

        if (distance > enemyFollowPlayer.AttackRange)
            monsterBotPlayerState = MonsterBotPlayerState.moving;
        else
            monsterBotPlayerState = MonsterBotPlayerState.attacking;
    }
    else
    {
        monsterBotPlayerState = MonsterBotPlayerState.Idle;
    }
        switch (monsterBotPlayerState)
        { 
            default:
            case MonsterBotPlayerState.Idle:
            break;
            case MonsterBotPlayerState.moving:
            break;
            case MonsterBotPlayerState.attacking:
            break;
        }
    }
    public void ChangeState(MonsterBotPlayerState newState)
{
    monsterBotPlayerState = newState;
}
}
