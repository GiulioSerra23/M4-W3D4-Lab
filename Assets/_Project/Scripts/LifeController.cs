using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LifeController : MonoBehaviour
{
    [SerializeField] private int _maxHp;
    [SerializeField] private int _currentHp;
    [SerializeField] private bool _startFullHp = true;

    [SerializeField] private UnityEvent<int, int> _onHpChanged;
    [SerializeField] private UnityEvent _onDefeated;

    private void Start()
    {
        if (_startFullHp)
        {
            SetHp(_maxHp);
        }
    }

    public int MaxHp { get => _maxHp; set => SetMaxHp(value); }

    public int Hp { get => _currentHp; set => SetHp(value); }

    public void SetMaxHp(int maxHp) => _maxHp = maxHp;

    private void SetHp(int hp)
    {
        hp = Mathf.Clamp(hp, 0, _maxHp);

        if (hp != _currentHp)
        {
            _currentHp = hp;
            _onHpChanged.Invoke(_currentHp, _maxHp);

            if (_currentHp <= 0)
            {
                _onDefeated.Invoke();
            }
        }
    }

    public void AddHp(int amount) => SetHp(_currentHp + amount);

    public void TakeDamage(int amount) => SetHp(_currentHp - amount);
}
