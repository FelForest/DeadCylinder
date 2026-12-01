using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public interface IMovable
{
    MovementStat GetMovementStat();
    UniTask MoveTo(Vector2 destination, CancellationToken token);
}
