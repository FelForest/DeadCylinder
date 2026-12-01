using UnityEngine;

public class MeleeSelector : IEnemyBehaviorSelector
{
    private IEnemyAction action;
    public IEnemyAction Select(Enemy instigator, Character target)
    {
        // 액션이 단순해서 여기는 이동 및 공격만 할듯하다
        /*if (instigator is IMovable movable)
        {
            
        }
        
        
        if (Vector2.Distance(instigator.transform.position, target.transform.position) <= 1 /*Todo : 여기에 사정거리 대입#1#)
        {
            
        }*/
        
        action = new MoveToTargetAction();
        
        return action;
    }
}
