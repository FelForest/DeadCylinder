using UnityEngine;

public class GameManager : MonoBehaviour
{
    // 플레이어 정보, 게임 현재 상태 저장 하는 용도로 쓸듯
    public static GameManager Instance {get; private set;}

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
    
    public PlayerState PlayerState { get; private set; } // ????
    
    
}
