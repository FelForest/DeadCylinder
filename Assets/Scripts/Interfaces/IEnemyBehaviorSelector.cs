public interface IEnemyBehaviorSelector
{
    IEnemyAction Select(Enemy instigator, Character target);
}
