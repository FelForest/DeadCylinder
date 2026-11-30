public interface IEnemyBehaviorSelector
{
    IEnemyAction Select(Character instigator, Character target);
}
