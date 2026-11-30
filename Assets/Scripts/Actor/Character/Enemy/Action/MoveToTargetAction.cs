using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class MoveToTargetAction : IEnemyAction
{
    public async UniTask Execute(Enemy instigator, Character target, CancellationToken token)
    {
        
        await UniTask.CompletedTask;
    }
}
