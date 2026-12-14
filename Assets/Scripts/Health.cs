using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int _maxValue = 3;

    private int _value;

    public event Action Died;

    private void Awake()
    {
        _value = _maxValue;
    }

    public void Incriment()
    {
        if (_value < _maxValue)
        {
            _value++;
        }
    }

    public void Decriment()
    {
        if (_value > 0)
        {
            _value--;
            
            if (_value == 0)
            {
                Died?.Invoke();
            }
        }
    }
}
