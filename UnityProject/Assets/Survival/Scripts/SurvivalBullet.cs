using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class SurvivalBullet : MonoBehaviour
{
    public static readonly List<SurvivalBullet> Active = new List<SurvivalBullet>();
    [SerializeField] private int _damage = 10;
    [SerializeField] private float _speed = 14f;
    [SerializeField] private float _lifetime = 3f;
    private Rigidbody2D _body;
    private bool _hit;
    private void Awake() { _body = GetComponent<Rigidbody2D>(); }
    private void OnEnable() { Active.Add(this); Destroy(gameObject, _lifetime); }
    private void OnDisable() { Active.Remove(this); }
    public void Launch(Vector2 direction) { _body.linearVelocity = direction.normalized * _speed; }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_hit) return;
        var health = other.GetComponent<SurvivalHealth>();
        if (health != null && !health.IsEnemy) return;
        if (health != null && health.IsDead) return;
        _hit = true;
        if (health != null) health.TakeDamage(_damage);
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
