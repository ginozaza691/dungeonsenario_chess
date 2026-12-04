using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class MonsterTargetFinder : MonoBehaviour
{
    public GameObject Target;
    public float radius;
    [SerializeField]LayerMask entityLayer;
    public Transform gfx;
    public GameObject fakeTarget;
    public string Tag = "Player";
   [SerializeField]EnemyFollowPlayer enemyFollowPlayer;
    [SerializeField]AIDestinationSetter aIDestinationSetter;
    void Awake()
    {
        aIDestinationSetter = GetComponent<AIDestinationSetter>();
        gfx = GetComponent<Transform>();
        enemyFollowPlayer = GetComponent<EnemyFollowPlayer>();
    }

    private void Start() 
    {
        radius = enemyFollowPlayer.lineofsite;
    }
    void Update()
    {Collider2D hit = Physics2D.OverlapCircle(gfx.position,radius,entityLayer);
if (hit != null && hit.CompareTag(Tag) && !fakeTarget)
{
    Target = hit.gameObject;
    aIDestinationSetter.target = Target.transform;
}
else if(fakeTarget != null)
        {
            Target = fakeTarget;
    aIDestinationSetter.target = fakeTarget.transform;
        }
else if(hit == null)
{
    Target = null;
    aIDestinationSetter.target = null;
}
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(gfx.position,radius);
    }

}
