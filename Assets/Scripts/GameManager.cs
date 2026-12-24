using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class GameManager : MonoBehaviour
{
    private const int ExperiencePerEnemy = 1;

    public static GameManager Instance { get; private set; }

    [Header("玩家")]
    [SerializeField, Tooltip("場景中的玩家單位。")]
    private PlayerUnit player;

    private readonly HashSet<EnemyUnit> enemies = new();

    public PlayerUnit Player => player;
    public int EnemyCount => enemies.Count;
    public int KillCount { get; private set; }
    public bool IsGameOver { get; private set; }

    public event Action GameOverStarted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("場景中存在重複的 GameManager，將移除重複物件。", this);
            Destroy(gameObject);
            return;
        }

        Instance = this;
        ValidateConfiguration();
    }

    private void OnEnable()
    {
        if (Instance != this || player == null)
        {
            return;
        }

        player.Died += HandlePlayerDeath;
    }

    private void OnDisable()
    {
        if (player != null)
        {
            player.Died -= HandlePlayerDeath;
        }
    }

    private void OnDestroy()
    {
        foreach (EnemyUnit enemy in enemies)
        {
            if (enemy != null)
            {
                enemy.Died -= HandleEnemyDeath;
            }
        }

        enemies.Clear();

        if (Instance == this)
        {
            Instance = null;
        }
    }

    public PlayerUnit GetPlayer()
    {
        return player;
    }

    public void RegisterEnemy(EnemyUnit enemy)
    {
        if (enemy == null || !enemies.Add(enemy))
        {
            return;
        }

        enemy.Died += HandleEnemyDeath;
    }

    public void UnregisterEnemy(EnemyUnit enemy)
    {
        if (enemy == null || !enemies.Remove(enemy))
        {
            return;
        }

        enemy.Died -= HandleEnemyDeath;
    }

    private void HandleEnemyDeath(EnemyUnit enemy)
    {
        if (IsGameOver || player == null || player.IsDead)
        {
            return;
        }

        KillCount++;
        player.AddExperience(ExperiencePerEnemy);
        Debug.Log($"擊殺 {enemy.name}，獲得 {ExperiencePerEnemy} EXP。", this);
    }

    public void HandlePlayerDeath(PlayerUnit deadPlayer)
    {
        if (IsGameOver || deadPlayer == null || deadPlayer != player)
        {
            return;
        }

        IsGameOver = true;
        Debug.Log("玩家死亡，準備切換到結果階段。", this);
        GameOverStarted?.Invoke();
    }

    [ContextMenu("課堂測試：玩家死亡")]
    private void TestPlayerDeath()
    {
        if (Application.isPlaying && !IsGameOver && player != null && !player.IsDead)
        {
            player.TakeDamage(player.CurrentHealth);
        }
    }

    private void ValidateConfiguration()
    {
        if (player == null)
        {
            Debug.LogError("GameManager 尚未設定 PlayerUnit。", this);
        }
    }
}

