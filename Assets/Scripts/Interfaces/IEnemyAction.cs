
using System.Threading;
using Cysharp.Threading.Tasks;

public interface IEnemyAction
{
    UniTask Execute(Enemy instigator, Character target, CancellationToken token);
}
