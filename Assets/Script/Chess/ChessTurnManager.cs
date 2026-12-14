using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class ChessTurnManager : MonoBehaviour
{
    public static ChessTurnManager Instance;

    public ChessPieceManager pieceManager;

    public bool isPlayerTurn = true;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (pieceManager == null) pieceManager = FindFirstObjectByType<ChessPieceManager>();

        // แสดงว่าเริ่มเกมเป็นเทิร์นผู้เล่น (ข้อความค้างไว้ตลอด)
        if (TurnIndicatorUI.Instance != null)
        {
            TurnIndicatorUI.Instance.UpdateTurnText("Player Phase");
        }

        // เริ่มเทิร์นแรกเป็นเทิร์นผู้เล่น → ให้ stamina point กับผู้เล่นทุกคน +1
        StaminaPoint.Instance?.OnPlayerTurnStart();
        SkillUIManager.Instance?.OnPlayerTurnStart();
        RegenManaForAllPlayers();
    }

    private void Update()
    {
        // We only need to check for turn end if it's the player's turn 
        // and they somehow completed all their moves. 
        // But usually, OnPieceMoved handles this.
    }

    public void OnPieceMoved(ChessPiece piece)
    {
        // player piece ที่ยังมี stamina เดินต่อได้
        if (piece.isPlayerPiece && StaminaPoint.Instance != null
            && StaminaPoint.Instance.HasStaminaPoint(piece.playerIndex))
        {
            piece.hasMovedThisTurn = false;
        }
        else
        {
            piece.hasMovedThisTurn = true;
        }
        CheckTurnEnd();
    }

    public void CheckTurnEnd()
    {
        // เทิร์นผู้เล่นจะจบเมื่อกดปุ่ม EndT เท่านั้น (ไม่ auto-end เมื่อเดินครบทุกตัว)
        if (isPlayerTurn) return;

        var allPieces = pieceManager.GetAllPieces();
        var currentTeamPieces = allPieces.Where(p => p.isPlayerPiece == isPlayerTurn).ToList();

        bool allMoved = currentTeamPieces.Count > 0 && currentTeamPieces.All(p => p.hasMovedThisTurn);

        if (allMoved || currentTeamPieces.Count == 0)
        {
            SwitchTurn();
        }
    }

    /// <summary>
    /// จบเทิร์นผู้เล่นด้วยการกดปุ่ม EndT — เริ่มเทิร์น monster ทันที
    /// (เทิร์น monster ยังจบแบบเดิม: เมื่อ monster ทุกตัวเดินครบ)
    /// </summary>
    public void EndPlayerTurn()
    {
        if (!isPlayerTurn)
        {
            Debug.Log("[ChessTurnManager] ไม่ใช่เทิร์นผู้เล่น — กด EndT ไม่ได้");
            return;
        }

        Debug.Log("[ChessTurnManager] ผู้เล่นกด EndT — จบเทิร์นผู้เล่น เริ่มเทิร์น monster");
        SwitchTurn();
    }

    private void SwitchTurn()
    {
        isPlayerTurn = !isPlayerTurn;
        
        var allPieces = pieceManager.GetAllPieces();
        foreach (var p in allPieces)
        {
            if (p.isPlayerPiece == isPlayerTurn)
            {
                p.hasMovedThisTurn = false;
                p.hasUsedActionThisTurn = false;
            }
        }

        Debug.Log("[ChessTurnManager] Turn switched to " + (isPlayerTurn ? "Player" : "Enemy"));
        pieceManager.ClearHighlight();

        if (!isPlayerTurn)
        {
            // แสดงค้างไว้ว่าเป็นเทิร์นของฝ่ายศัตรู
            if (TurnIndicatorUI.Instance != null)
            {
                TurnIndicatorUI.Instance.UpdateTurnText("Enemy Phase");
            }
            StartCoroutine(EnemyTurnCoroutine());
        }
        else
        {
            // แสดงค้างไว้ว่าเป็นเทิร์นของผู้เล่น
            if (TurnIndicatorUI.Instance != null)
            {
                TurnIndicatorUI.Instance.UpdateTurnText("Player Phase");
            }

            // เริ่มเทิร์นผู้เล่น → ผู้เล่นทุกคนได้ stamina point +1 (สูงสุด 5) และ mana +10
            StaminaPoint.Instance?.OnPlayerTurnStart();
            SkillUIManager.Instance?.OnPlayerTurnStart();
            RegenManaForAllPlayers();
        }
    }

    private IEnumerator EnemyTurnCoroutine()
    {
        yield return new WaitForSeconds(0.5f);

        var allPieces = pieceManager.GetAllPieces();
        var enemyPieces = allPieces.Where(p => !p.isPlayerPiece).ToList();

        foreach (var enemy in enemyPieces)
        {
            if (enemy == null || enemy.hasMovedThisTurn) continue;

            MoveEnemyTowardsPlayer(enemy);
            enemy.hasMovedThisTurn = true;

            // รอ slide animation จบ + delay เล็กน้อย
            yield return new WaitUntil(() => !pieceManager.isSliding);
            yield return new WaitForSeconds(0.15f);
        }

        // ข้อความ "Enemy Phase" จะค้างไว้จนกว่าจะจบเทิร์นศัตรู

        CheckTurnEnd();
    }

    private void MoveEnemyTowardsPlayer(ChessPiece enemy)
    {
        var allPieces = pieceManager.GetAllPieces();
        var playerPieces = allPieces.Where(p => p.isPlayerPiece).ToList();

        if (playerPieces.Count == 0) return;

        // Find nearest player
        ChessPiece nearestPlayer = null;
        float minDistance = float.MaxValue;
        foreach (var p in playerPieces)
        {
            float dist = Vector2.Distance(enemy.cell, p.cell);
            if (dist < minDistance)
            {
                minDistance = dist;
                nearestPlayer = p;
            }
        }

        if (nearestPlayer == null) return;

        // เช็คว่าอยู่ติดกันไหม (ระยะ 1 ช่อง ตรง+เฉียง) → โจมตีแทนเดิน
        if (IsAdjacent(enemy.cell, nearestPlayer.cell))
        {
            EnemyAttackPlayer(enemy, nearestPlayer);
            return;
        }

        // เดินเข้าหา
        var moves = enemy.GetMovableCells();
        moves.RemoveAll(m => playerPieces.Any(p => p.cell == m));

        if (moves.Count > 0)
        {
            Vector2Int bestMove = moves[0];
            float bestDist = Vector2.Distance(bestMove, nearestPlayer.cell);
            foreach (var m in moves)
            {
                float d = Vector2.Distance(m, nearestPlayer.cell);
                if (d < bestDist) { bestDist = d; bestMove = m; }
            }
            pieceManager.MovePiece(enemy, bestMove);
        }
    }

    private bool IsAdjacent(Vector2Int a, Vector2Int b)
    {
        int dx = Mathf.Abs(a.x - b.x);
        int dy = Mathf.Abs(a.y - b.y);
        return dx <= 1 && dy <= 1 && (dx + dy > 0);
    }

    private void EnemyAttackPlayer(ChessPiece enemy, ChessPiece player)
    {
        // คำนวณดาเมจจาก MonsterStatus
        float damage = 10f;
        var ms = enemy.GetComponent<MonsterStatus>();
        if (ms != null)
            damage = ms.damgeMonster > 0 ? ms.damgeMonster : (ms.monsterSO != null ? ms.monsterSO.damgeMonster : 10f);

        // ลดเลือด player
        var hm = player.GetComponent<HealthManager>();
        bool isDead = false;
        if (hm != null)
        {
            hm.takingDamage(damage);
            if (hm.healthAmount <= 0) isDead = true;
        }

        Debug.Log($"[EnemyAttack] {enemy.name} ตี {player.name} ด้วยดาเมจ {damage}");

        // visual effect
        CombatEffect.Play(this, enemy.gameObject, player.gameObject);

        // knockback 1 บล็อก
        Vector2Int dir = player.cell - enemy.cell;
        int pushX = dir.x == 0 ? 0 : (int)Mathf.Sign(dir.x);
        int pushY = dir.y == 0 ? 0 : (int)Mathf.Sign(dir.y);
        Vector2Int knockbackCell = player.cell + new Vector2Int(pushX, pushY);

        if (pieceManager.IsInsideBoard(knockbackCell)
            && pieceManager.IsWalkablePath(knockbackCell)
            && pieceManager.IsCellEmpty(knockbackCell))
        {
            pieceManager.ForceMovePiece(player, knockbackCell);
            Debug.Log($"[EnemyAttack] {player.name} กระเด็นไป {knockbackCell}");
        }

        if (isDead)
            pieceManager.RemovePiece(player.cell);
    }

    /// <summary>
    /// เติม mana ให้ผู้เล่นทุกคนตอนเริ่มเทิร์น (Design: +10 per turn)
    /// </summary>
    private void RegenManaForAllPlayers()
    {
        if (pieceManager == null) return;

        var allPieces = pieceManager.GetAllPieces();
        foreach (var piece in allPieces)
        {
            if (piece != null && piece.isPlayerPiece)
            {
                var mana = piece.GetComponent<PlayerMana>();
                if (mana != null)
                {
                    mana.RegenOnTurnStart();
                    Debug.Log($"[ChessTurnManager] {piece.name} ได้รับ mana +{mana.manaRegenPerTurn}");
                }
            }
        }
    }
}
