using System;
using System.Collections.Generic;
using UnityEngine;

public class SurvivalHealth : MonoBehaviour
{
    public static readonly List<SurvivalHealth> Enemies = new List<SurvivalHealth>();
    [SerializeField] private int _maxHealth = 20;
    [SerializeField] private bool _isEnemy = true;
    [SerializeField] private bool _isBoss;
    [SerializeField] private Transform _barFill;
    private Vector3 _barScale;
    public int Current { get; private set; }
    public int Maximum => _maxHealth;
    public bool IsEnemy => _isEnemy;
    public bool IsBoss => _isBoss;
    public bool IsDead => Current <= 0;
    public event Action<SurvivalHealth> Died;
    public event Action<SurvivalHealth> Changed;

    private void Awake()
    {
        if (_barFill != null) _barScale = _barFill.localScale;
        ResetHealth();
    }
    private void OnEnable() { if (_isEnemy && !Enemies.Contains(this)) Enemies.Add(this); }
    private void OnDisable() { Enemies.Remove(this); }
    public void ResetHealth()
    {
        Current = _maxHealth;
        UpdateBar();
        Changed?.Invoke(this);
    }
    public void TakeDamage(int damage)
    {
        if (IsDead || damage <= 0) return;
        Current = Mathf.Max(0, Current - damage);
        UpdateBar();
        Changed?.Invoke(this);
        if (!IsDead) return;
        Enemies.Remove(this);
        Died?.Invoke(this);
        if (_isEnemy) { gameObject.SetActive(false); Destroy(gameObject); }
    }
    private void UpdateBar()
    {
        if (_barFill != null) _barFill.localScale = new Vector3(_barScale.x * Current / _maxHealth, _barScale.y, _barScale.z);
    }
}
