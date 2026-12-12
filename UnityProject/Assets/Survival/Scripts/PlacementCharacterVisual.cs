using UnityEngine;

public class PlacementCharacterVisual : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _visual;
    [SerializeField] private PlacementBurst _deathBurst;
    [SerializeField] private PlacementBurst _damageBurst;
    [SerializeField] private bool _pencil;
    private SurvivalHealth _health;
    private Rigidbody2D _body;
    private Vector3 _basePosition;
    private Vector3 _baseScale;
    private int _lastHealth;
    private float _flashUntil;

    private void Awake()
    {
        _health = GetComponent<SurvivalHealth>();
        _body = GetComponent<Rigidbody2D>();
        _basePosition = _visual.transform.localPosition;
        _baseScale = _visual.transform.localScale;
    }
    private void OnEnable()
    {
        if (_health == null) return;
        _lastHealth = _health.Current;
        _health.Changed += OnHealthChanged;
        _health.Died += OnDied;
    }
    private void OnDisable()
    {
        if (_health == null) return;
        _health.Changed -= OnHealthChanged;
        _health.Died -= OnDied;
    }
    private void OnHealthChanged(SurvivalHealth health)
    {
        if (health.Current < _lastHealth)
        {
            _flashUntil = Time.time + 0.16f;
            if (!health.IsEnemy && _damageBurst != null) Instantiate(_damageBurst, transform.position, Quaternion.identity);
        }
        _lastHealth = health.Current;
    }
    private void OnDied(SurvivalHealth health)
    {
        if (health.IsEnemy && _deathBurst != null) Instantiate(_deathBurst, transform.position, Quaternion.identity);
    }
    private void LateUpdate()
    {
        if (_pencil)
        {
            Vector2 direction = _body.linearVelocity;
            if (direction.sqrMagnitude > 0.01f) _visual.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            return;
        }
        if (_health.IsDead) { _visual.color = new Color(0.6f, 0.6f, 0.65f); return; }
        float speed = _body.linearVelocity.magnitude;
        float wave = Mathf.Sin(Time.time * (speed > 0.1f ? 12f : 3f));
        _visual.transform.localPosition = _basePosition + new Vector3(0, wave * (speed > 0.1f ? 0.045f : 0.018f), 0);
        _visual.transform.localScale = new Vector3(_baseScale.x * (1f - wave * 0.018f), _baseScale.y * (1f + wave * 0.018f), _baseScale.z);
        _visual.transform.localRotation = Quaternion.Euler(0, 0, speed > 0.1f ? wave * 3f : wave);
        _visual.color = Time.time < _flashUntil ? new Color(1f, 0.3f, 0.3f) : Color.white;
    }
}
