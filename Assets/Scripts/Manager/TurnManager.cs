using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 게임의 턴들을 관리하는 객체
// 턴
    // 플레이어
    // 발사 (실린더)
    // 행동 전 상태이상
    // 몬스터
    // 행동 후 상태이상
    // 플레이어


public enum TurnPhase
{
    None,
    Player,
    Fire,
    PreEnemy,
    Enemy,
    PostEnemy,
}


public class TurnManager
{
    // BattleManager에서 player랑 enemyManager를 집어 넣어 줄거 같긴한데 고민 중
    private readonly IBehavior player;
    private readonly IBehavior enemyManager;
    
    public void Initialize()
    {
        
    }

    public TurnManager(IBehavior player, IBehavior enemyManager)
    {
        this.player = player;
        this.enemyManager = enemyManager;
    }
    
    public async UniTask RunTurn(CancellationToken token)
    {
        await PlayerPhase(token);
        await FirePhase(token);
        await PreEnemyPhase(token);
        await EnemyPhase(token);
        await PostEnemy(token);
    }

    async UniTask PlayerPhase(CancellationToken token)
    {
        await player.Behave(token);
    }

    async UniTask FirePhase(CancellationToken token)
    {
        await UniTask.WaitForSeconds(1.0f, false, PlayerLoopTiming.Update, token);
        Debug.Log("Fire Phase");
    }

    async UniTask PreEnemyPhase(CancellationToken token)
    {
        await UniTask.WaitForSeconds(1.0f, false, PlayerLoopTiming.Update, token);
        Debug.Log("PreEnemy Phase");
    }

    async UniTask EnemyPhase(CancellationToken token)
    {
        await enemyManager.Behave(token);
    }

    async UniTask PostEnemy(CancellationToken token)
    {
        await UniTask.WaitForSeconds(1.0f, false, PlayerLoopTiming.Update, token);
        Debug.Log("PostEnemy Phase");
    }
}
