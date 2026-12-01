using System;

// 체력 관리를 위한 컴포넌트

public class Health
{
    public event Action<int> OnHealthChanged;
    public event Action OnDeath;
    
    public int Max { get; private set; } // 0이상 되도록 만들어야 할지는 의문

    private int _current;

    public int Current
    {
        get => _current;

        private set
        {
            int next = Math.Clamp(value, 0, Max);

            if (next == _current)
            {
                return;
            }
            
            _current = next;
            OnHealthChanged?.Invoke(_current);
        }
    }

    public Health(int max)
    {
        Max = max;
    }
}