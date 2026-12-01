using UnityEngine;

// 신에 올라가는 객체이며, player랑 enemy의 상위 객체이다
// 체력, 상태이상 적용 하는거 정도를 가지고 있게 하려함

public class Character : MonoBehaviour
{
    // 초기 세팅용
    public virtual void Init()
    {
        
    }

    protected virtual void Die()
    {
        
    }
}
