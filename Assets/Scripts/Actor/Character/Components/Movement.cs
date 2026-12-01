using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

// 캐릭터의 이동 담당

[RequireComponent(typeof(Rigidbody2D))]
public class Movement : MonoBehaviour, IMovable
{
    // 원하는 목표로 이동하는 함수 -> Rigidbody2D로 이동 시킬 생각
    
    private Rigidbody2D rigidbody2D;
    private MovementStat stat;

    public void init()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();

        if (TryGetComponent<EnemyStat>(out var es))
        {
            stat = es.Movement;
        }
    }

    public MovementStat GetMovementStat() => stat;

    public async UniTask MoveTo(Vector2 destination, CancellationToken token)
    {
        Debug.Log($"Position : {rigidbody2D.position}");
        Debug.Log($"Destination : {destination}");
        Debug.Log($"Speed : {stat.MoveSpeed}");
        Debug.Log($"TimeScale : {Time.timeScale}");
        
        await rigidbody2D.DOMove(destination, stat.MoveSpeed)
            .SetSpeedBased()
            .SetEase(Ease.Linear)
            .SetUpdate(UpdateType.Fixed)
            .ToUniTask(cancellationToken : token);
    }
}
