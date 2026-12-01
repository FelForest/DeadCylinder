using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using SerializeReferenceEditor;

// EnemyManager에게 등록 시켜서 관리하도록 만들기




[RequireComponent(typeof(EnemyController))]
[RequireComponent(typeof(Movement))]
[RequireComponent(typeof(EnemyStat))]

public class Enemy : Character
{
    public event Action<Enemy> OnDeath;
    
    [Header("Components")]
    EnemyController  controller;
    EnemyStat stat;
    Movement movement;
    
    public void Init(EnemyStatData data)
    {
        base.Init();
        CacheComponents();
        stat.Init(data);
        InitializeComponents();
    }
    
    // 컴포넌트 찾기
    protected virtual void CacheComponents()
    {
        controller = GetComponent<EnemyController>();
        stat = GetComponent<EnemyStat>();
        movement = GetComponent<Movement>();
    }
    
    // 컴포넌트 초기화
    protected virtual void InitializeComponents()
    {
        controller.Init();
        movement.init();
    }
    
    
    protected virtual void Die()
    {
        OnDeath?.Invoke(this);
    }
    
    
    public UniTask Behave(Character target, CancellationToken token)
    {
        Debug.Log(gameObject.name + " behave");
        IEnemyAction action = controller.Select(this, target);
        return action.Execute(this, target, token);
    }
}