using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(SurvivalHealth))]
public class SurvivalPlayer : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _shotInterval = 0.24f;
    [SerializeField] private float _damageCooldown = 0.8f;
    [SerializeField] private SurvivalBullet _bulletPrefab;
    private Rigidbody2D _body;
    private SurvivalHealth _health;
    private UnityEngine.InputSystem.InputAction _moveAction;
    private Vector2 _move;
    private float _nextShot;
    private float _nextDamage;
    public SurvivalHealth Health => _health;
    public bool Playing { get; set; } = true;

    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        _health = GetComponent<SurvivalHealth>();
        _moveAction = new UnityEngine.InputSystem.InputAction("Move", UnityEngine.InputSystem.InputActionType.Value);
        _moveAction.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        _moveAction.performed += OnMove;
        _moveAction.canceled += OnMove;
    }
    private void OnEnable() { _moveAction.Enable(); }
    private void OnDisable() { _moveAction.Disable(); _move = Vector2.zero; }
    private void OnDestroy() { _moveAction.Dispose(); }
    private void OnMove(UnityEngine.InputSystem.InputAction.CallbackContext context) { _move = context.ReadValue<Vector2>(); }
    private void FixedUpdate() { _body.linearVelocity = Playing && !_health.IsDead ? Vector2.ClampMagnitude(_move, 1f) * _moveSpeed : Vector2.zero; }
    private void Update()
    {
        if (!Playing || _health.IsDead || Time.time < _nextShot) return;
        SurvivalHealth nearest = null;
        float distance = float.PositiveInfinity;
        foreach (var enemy in SurvivalHealth.Enemies)
        {
            if (enemy == null || enemy.IsDead) continue;
            float candidate = ((Vector2)(enemy.transform.position - transform.position)).sqrMagnitude;
            if (candidate < distance) { nearest = enemy; distance = candidate; }
        }
        if (nearest == null) return;
        Vector2 direction = nearest.transform.position - transform.position;
        var bullet = Instantiate(_bulletPrefab, transform.position, Quaternion.identity);
        bullet.Launch(direction);
        _nextShot = Time.time + _shotInterval;
    }
    public void ReceiveContactDamage(int damage)
    {
        if (!Playing || Time.time < _nextDamage || _health.IsDead) return;
        _nextDamage = Time.time + _damageCooldown;
        _health.TakeDamage(damage);
    }
    public void ResetPlayer()
    {
        _body.position = Vector2.zero;
        _body.linearVelocity = Vector2.zero;
        _nextDamage = 0f;
        _nextShot = 0f;
        Playing = true;
        _health.ResetHealth();
    }
}
