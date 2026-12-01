using UnityEngine;

// 적들의 스탯을 관리하는 것
// 일단 체력, 이동 속도, 이동 거리 정도만 만들 예정
public class EnemyStat : MonoBehaviour
{
    public Health Health {get; private set;}
    public MovementStat Movement {get; private set;}
    
    // 클래스 까지 필요한가? 싶은거
    
    
    public void Init(EnemyStatData data)
    {
        Health = new Health(data.MaxHealth);
        Movement = new MovementStat(data.MoveDistance, data.MoveSpeed);
    }
}
