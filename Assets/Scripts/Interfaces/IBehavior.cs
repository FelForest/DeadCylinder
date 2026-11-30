using System.Threading;
using Cysharp.Threading.Tasks;

public interface IBehavior
{
    UniTask Behave(CancellationToken token);
}
