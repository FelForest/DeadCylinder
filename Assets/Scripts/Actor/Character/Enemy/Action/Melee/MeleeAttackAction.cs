using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 근접 공격 액션
public class MeleeAttackAction : IEnemyAction
{
    public UniTask Execute(Enemy instigator, Character target, CancellationToken token)
    {
        // 애니메이션 동작
        // hit 확인하기
        // 스탯? 모르겠다 이것도 Effect에 담아서 넘길거니
        
        return UniTask.CompletedTask;
    }
}
