using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class MoveToTargetAction : IEnemyAction
{
    public UniTask Execute(Enemy instigator, Character target, CancellationToken token)
    {
        if (instigator != null && instigator.TryGetComponent<IMovable>(out var movable))
        {
            Vector2 startPosition = instigator.transform.position;
            Vector2 targetPosition = target.transform.position;
        
            float targetDistance = Vector2.Distance(startPosition, targetPosition);
            
            MovementStat stat = movable.GetMovementStat();
        
            float distance = Mathf.Min(targetDistance, stat.MoveDistance);
        
            Vector2 direction = (targetPosition - startPosition).normalized;
        
            Vector2 distination = startPosition + direction * distance;

            //float duration = distance / stat.MoveSpeed;

            return movable.MoveTo(distination, token);
        }
        
        return UniTask.CompletedTask;
    }
}
