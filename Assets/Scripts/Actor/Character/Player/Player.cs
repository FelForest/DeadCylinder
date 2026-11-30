using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Player : Character, IBehavior
{
    public UniTask Behave(CancellationToken token)
    {
        Debug.Log("Player behave");
        return UniTask.CompletedTask;
    }
}
