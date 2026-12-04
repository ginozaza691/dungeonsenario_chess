using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class TargetFinder : MonoBehaviour
{
    public bool Callback;
    public GameObject Target;
    public float radius;
    [SerializeField]LayerMask entityLayer;
    public Transform gfx;
    public string Tag = "Enemy";
    playerAutoplay playerAutoplay;
    [SerializeField]AIDestinationSetter aIDestinationSetter;
    bool AttkGroup = false;

    
    private float startupDelay = 0.2f;

    private void Start() 
    {
        gfx = GetComponent<Transform>();
        playerAutoplay = GetComponent<playerAutoplay>();
        radius = playerAutoplay.lineofsite;
        aIDestinationSetter = GetComponent<AIDestinationSetter>();
    }

    void Update()
    {
        if (startupDelay > 0f)
        {
            startupDelay -= Time.deltaTime;
            return; 
        }

        if (playerAutoplay.outOfRange())
        {
            ClearCurrentTarget();
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            Callback = !Callback;
            if (Callback) ClearCurrentTarget();
        }

        // 🌟 บังคับหาเป้าหมายใหม่เมื่อสลับโหมด
        if (Input.GetKeyDown(KeyCode.Z) && !AttkGroup)
        {
            AttkGroup = true;
            ClearCurrentTarget(); // เคลียร์เป้าหมายเดิมเพื่อวิ่งไปรุม
        }
        if (Input.GetKeyDown(KeyCode.X) && AttkGroup)
        {
            AttkGroup = false;
            ClearCurrentTarget(); // เคลียร์เป้าหมายเดิมเพื่อกระจายกันตี
        }

        if (Callback || playerAutoplay.isLeader)
        {
            return; 
        }

        if (Target == null)
        {
            FindNewTarget();
        }

        if (Target != null)
        {
            float distanceToTarget = Vector2.Distance(gfx.position, Target.transform.position);
            
            if (distanceToTarget > radius)
            {
                ClearCurrentTarget();
            }
        }
    }

public void ClearCurrentTarget()
    {
        if (Target != null)
        {
            if (Target.TryGetComponent(out EnemyFollowPlayer enemy))
            {
                enemy.getTargeted = false; 
            }
        }

        Target = null;
        if (aIDestinationSetter != null)
        {
            aIDestinationSetter.target = null;
        }
    }

private void FindNewTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(gfx.position, radius, entityLayer);


        if (AttkGroup)
        {
            foreach (var hit in hits)
            {
                if (hit.CompareTag(Tag) && hit.TryGetComponent(out EnemyFollowPlayer enemy))
                {
                    if (enemy.getTargeted) 
                    {
                        AssignTarget(hit.gameObject, enemy);
                        return; 
                    }
                }
            }
        }


        foreach (var hit in hits)
        {
            if (hit.CompareTag(Tag) && hit.TryGetComponent(out EnemyFollowPlayer enemy))
            {

                if (!enemy.getTargeted || AttkGroup)
                {
                    AssignTarget(hit.gameObject, enemy);
                    return;
                }
            }
        }
    }
    private void AssignTarget(GameObject newTarget, EnemyFollowPlayer enemyScript)
    {
        Target = newTarget;
        aIDestinationSetter.target = Target.transform;
        enemyScript.getTargeted = true;
    }
    }
