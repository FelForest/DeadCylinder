using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;


// 신에 올라온 Enemy 관리용

public class EnemyManager : IBehavior
{
    readonly List<Enemy> enemies = new();
    EnemySpawner spawner;
    // 테스트용 Enemy
    EnemyStatData prefabEnemy;
    
    // 일단 플레이어 가져오기 여기 있는게 맞는거 같긴한데
    private Character Target;
    
    // Todo : Table로 가져올듯
    public EnemyManager(EnemySpawner enemySpawner)
    {
        spawner = enemySpawner;
    }
    
    // 생성 Todo : 이건 추후 고칠건데, 아마 테이블 가져와서 여기에서 잘 뽑아서 그거 가지고 스폰 시키는 방식으로 할듯
    public void Spawn()
    {
        var enemy = spawner.Spawn(prefabEnemy);
        
        Register(enemy);
    }
    
    // 초기 세팅
    public void Init(Character target, EnemyStatData prefab)
    {
        Target = target;
        prefabEnemy = prefab;
    }
    
    
    // enemy 등록 및 제거
    
    public void Register(Enemy enemy)
    {
        if (enemies.Contains(enemy))
        {
            return;
        }
        
        enemies.Add(enemy);
        enemy.OnDeath += Unregister;
    }

    public void Unregister(Enemy enemy)
    {
        if (enemies.Remove(enemy))
        {
            enemy.OnDeath -= Unregister;
        }
    }
    
    // TurnManager가 호출하는 용도, pre, enemy, post를 같이 호출하는 용도
    public UniTask Behave(CancellationToken token)
    {
        List<UniTask> tasks = new();
        
        // 이동 중일때는 죽어버릴 일이 있나? 싶긴한데 순회중에 문제 생길 수도 있으니
        foreach (Enemy enemy in enemies.ToArray())
        {
            // Target를 player로 해야하는데 일단 여기 하나만 캐싱한다고 하면 괜찮을듯
            tasks.Add(enemy.Behave(Target, token));
        }

        return UniTask.WhenAll(tasks);
    }
}
