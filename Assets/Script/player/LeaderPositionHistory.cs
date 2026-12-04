using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct LeaderFrame
{
    public Vector2 position;
    public bool isJumping;
    public bool faceRight;
}

public class LeaderPositionHistory : MonoBehaviour
{
    public List<LeaderFrame> frames = new List<LeaderFrame>();
    public int maxFrame = 300;

    Rigidbody2D rb;
    [SerializeField] Transform visualRoot;
    [SerializeField] Transform main;

    void Awake()
{
    rb = GetComponent<Rigidbody2D>();
    main = GetComponent<Transform>();

    if (visualRoot == null)
    {
        var move = GetComponent<PlayerMovement>();
        var auto = GetComponent<playerAutoplay>();

        if (move != null) visualRoot = move.GetVisualRoot();
        else if (auto != null) visualRoot = auto.GetVisualRoot();
        else visualRoot = transform;
    }
}

    void FixedUpdate()
    {
        
        if (rb == null) return;

        LeaderFrame frame = new LeaderFrame
        {
            position = rb.position,
            isJumping = rb.linearVelocity.y > 0.1f,
            faceRight = main.localScale.x > 0
        };

        frames.Insert(0, frame);

        if (frames.Count > maxFrame)
            frames.RemoveAt(frames.Count - 1);
    }
}
