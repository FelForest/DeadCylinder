using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using SerializeReferenceEditor;

// EnemyManager에게 등록 시켜서 관리하도록 만들기

public class Enemy : Character
{
    public event Action<Enemy> OnDeath;
    
    [Header("Components")]
    [SerializeReference, SR]
    private IEnemyBehaviorSelector selector;

    public override void Init()
    {
        base.Init();
        CacheComponents();
        InitializeComponents();
    }
    
    // 컴포넌트 찾기
    protected virtual void CacheComponents()
    {
        selector = GetComponent<IEnemyBehaviorSelector>();
    }
    
    // 컴포넌트 초기화
    protected virtual void InitializeComponents()
    {
        
    }
    
    
    protected virtual void Die()
    {
        OnDeath?.Invoke(this);
    }
    
    
    public UniTask Behave(Character target, CancellationToken token)
    {
        Debug.Log(gameObject.name + " behave");
        IEnemyAction action = selector.Select(this, target);
        action.Execute(this, target, token);
        
        return UniTask.CompletedTask;
    }
}