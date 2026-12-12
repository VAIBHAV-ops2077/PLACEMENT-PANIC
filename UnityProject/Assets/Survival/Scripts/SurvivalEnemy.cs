using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SurvivalHealth))]
public class SurvivalEnemy : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 2f;
    [SerializeField] private int _contactDamage = 10;
    private Rigidbody2D _body;
    private SurvivalHealth _health;
    private SurvivalPlayer _player;
    private void Awake() { _body = GetComponent<Rigidbody2D>(); _health = GetComponent<SurvivalHealth>(); }
    public void Initialize(SurvivalPlayer player) { _player = player; }
    private void FixedUpdate()
    {
        _body.linearVelocity = _player != null && _player.Playing && !_health.IsDead
            ? ((Vector2)(_player.transform.position - transform.position)).normalized * _moveSpeed : Vector2.zero;
    }
    private void OnCollisionEnter2D(Collision2D collision) { Attack(collision); }
    private void OnCollisionStay2D(Collision2D collision) { Attack(collision); }
    private void Attack(Collision2D collision)
    {
        if (_player != null && !_health.IsDead && collision.gameObject == _player.gameObject)
            _player.ReceiveContactDamage(_contactDamage);
    }
}
