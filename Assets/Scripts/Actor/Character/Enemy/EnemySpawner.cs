using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public Enemy pre;

    public Enemy Spawn(Enemy prefab)
    {
        // Todo : 추후 생성 위치를 정해둘것 // 아마 슽더스는 모든 방을 프리팹으로 만들어 놓고, 거기에서 랜덤하게 뽑아 올듯
        return Instantiate(prefab);
    }

    public Enemy Spawn(EnemyType type)
    {
        return new Enemy();
    }

    public Enemy Spawn(EnemyStatData data)
    {
        var enemy = Instantiate(pre);
        enemy.Init(data);

        return enemy;
    }
}
