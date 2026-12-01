using SerializeReferenceEditor;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("AI")]
    [SerializeReference, SR]
    IEnemyBehaviorSelector selector;

    public void Init()
    {
        if (selector == null)
        {
            Debug.LogError($"{gameObject.name}'s selector is null", this);
        }
    }
    
    public IEnemyAction Select(Enemy instigator, Character target)
    {
        return selector.Select(instigator,  target);
    }
}
