using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;


// 전투에 관한 것들을 관리하는 곳
// TurnManager랑 EnemyManager, player, enemy 이렇게 관리하는 용도일듯
// 매 전투마다 -> 전투 방을 하나씩 들어갈때 마다 새로 생성 시키고 삭제시키는 방향으로 하자 -> 추후 문제 생기면 그때가서 생각하고

public class BattleManager : MonoBehaviour
{
    
    // GM에게 playerState 받아와서 player 생성
    [SerializeField] Player player;
    
    // 여기에 있는게 맞는지 모르겠지만 일단 놓을때 없으니
    [SerializeField] EnemySpawner spawner;
    
    // 테스트용 Enemy
    [SerializeField] EnemyStatData prefabEnemy;
    
    // EnemyManager 생성
    EnemyManager enemyManager;

    // TurnManager 생성
    TurnManager turnManager;
    
    // 관리용 토큰소스
    CancellationTokenSource battle_cts;
    
    // 재진입 방지용
    bool isRunning = false;

    void Awake()
    {
        enemyManager = new(spawner);
        enemyManager.Init(player, prefabEnemy);
        turnManager = new(player,  enemyManager);
        
        battle_cts = new();
    }

    public void Spawn()
    {
        enemyManager.Spawn();
    }
    
    public void StartBattle()
    {
        if (isRunning || battle_cts.IsCancellationRequested)
        {
            return;
        }
        
        RunBattle().Forget();
    }

    async UniTask RunBattle()
    {
        isRunning = true;
        CancellationToken token = battle_cts.Token;

        try
        {
            await turnManager.RunTurn(token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // 취소 처리 하기
        }
        finally
        {
            isRunning = false;
        }
    }

    public void EndBattle()
    {
        battle_cts?.Cancel();
    }

    void OnDisable()
    {
        battle_cts?.Cancel();
        battle_cts?.Dispose();
    }
}
