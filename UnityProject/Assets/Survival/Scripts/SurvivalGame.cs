using UnityEngine;

public class SurvivalGame : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private SurvivalPlayer _player;
    [SerializeField] private SurvivalEnemy _enemyPrefab;
    [SerializeField] private SurvivalEnemy _bossPrefab;
    [SerializeField] private TMPro.TMP_Text _healthText;
    [SerializeField] private TMPro.TMP_Text _scoreText;
    [SerializeField] private UnityEngine.UI.Image _playerHealthFill;
    [SerializeField] private GameObject _bossPanel;
    [SerializeField] private TMPro.TMP_Text _bossText;
    [SerializeField] private UnityEngine.UI.Image _bossHealthFill;
    [SerializeField] private GameObject _endPanel;
    [SerializeField] private TMPro.TMP_Text _endText;
    [SerializeField] private UnityEngine.UI.Button _restartButton;
    [Header("Arena and Spawning")]
    [SerializeField] private Vector2 _arenaHalfSize = new Vector2(12f, 7f);
    [SerializeField] private float _spawnRadius = 5f;
    [SerializeField] private float _spawnInterval = 0.85f;
    [SerializeField] private int _bossKillThreshold = 30;
    private float _nextSpawn;
    private SurvivalHealth _boss;
    private bool _bossStarted;
    public int KillScore { get; private set; }
    public bool Ended { get; private set; }

    private void Start()
    {
        _player.Health.Died += OnPlayerDied;
        _player.Health.Changed += UpdatePlayerHud;
        _restartButton.onClick.AddListener(Restart);
        Restart();
    }
    private void Update()
    {
        if (Ended || _bossStarted || Time.time < _nextSpawn) return;
        SpawnEnemy(false);
        _nextSpawn = Time.time + _spawnInterval;
    }
    private Vector2 SpawnPosition()
    {
        Vector2 limit = _arenaHalfSize - Vector2.one;
        for (int i = 0; i < 80; i++)
        {
            Vector2 point = new Vector2(Random.Range(-limit.x, limit.x), Random.Range(-limit.y, limit.y));
            if (Vector2.Distance(point, _player.transform.position) >= _spawnRadius) return point;
        }
        return new Vector2(_player.transform.position.x > 0 ? -limit.x : limit.x, _player.transform.position.y > 0 ? -limit.y : limit.y);
    }
    private void SpawnEnemy(bool boss)
    {
        var enemy = Instantiate(boss ? _bossPrefab : _enemyPrefab, SpawnPosition(), Quaternion.identity);
        enemy.Initialize(_player);
        var health = enemy.GetComponent<SurvivalHealth>();
        health.Died += OnEnemyDied;
        if (boss)
        {
            _boss = health;
            _bossPanel.SetActive(true);
            health.Changed += UpdateBossHud;
            UpdateBossHud(health);
        }
    }
    private void OnEnemyDied(SurvivalHealth health)
    {
        if (Ended) return;
        if (health.IsBoss) { Finish(true); return; }
        KillScore++;
        UpdateScore();
        if (KillScore < _bossKillThreshold || _bossStarted) return;
        _bossStarted = true;
        ClearEnemies();
        ClearBullets();
        SpawnEnemy(true);
    }
    private void UpdatePlayerHud(SurvivalHealth health)
    {
        _healthText.text = "Student Energy  " + health.Current + " / " + health.Maximum;
        _playerHealthFill.fillAmount = (float)health.Current / health.Maximum;
    }
    private void UpdateBossHud(SurvivalHealth health)
    {
        _bossText.text = "Corporate Pressure  " + health.Current + " / " + health.Maximum;
        _bossHealthFill.fillAmount = (float)health.Current / health.Maximum;
    }
    private void UpdateScore() { _scoreText.text = "Exam Papers Destroyed\n" + KillScore + " / " + _bossKillThreshold; }
    private void OnPlayerDied(SurvivalHealth health) { Finish(false); }
    private void Finish(bool win)
    {
        Ended = true;
        _player.Playing = false;
        _player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        ClearEnemies();
        ClearBullets();
        _endText.text = win
            ? "CONGRATULATIONS!\nYOU ARE HIRED!\n<size=21>CTC: Competitive Exposure.\nExperience Required: 3 Years.</size>\n<size=23>Exam Papers Destroyed: " + KillScore + "</size>"
            : "GAME OVER\n<size=27>Backlogs won this round.</size>\n<size=23>Exam Papers Destroyed: " + KillScore + "</size>";
        _endPanel.SetActive(true);
    }
    private void ClearEnemies()
    {
        var enemies = SurvivalHealth.Enemies.ToArray();
        foreach (var health in enemies)
        {
            if (health == null) continue;
            health.gameObject.SetActive(false);
            Destroy(health.gameObject);
        }
    }
    private void ClearBullets()
    {
        var bullets = SurvivalBullet.Active.ToArray();
        foreach (var bullet in bullets)
        {
            if (bullet == null) continue;
            bullet.gameObject.SetActive(false);
            Destroy(bullet.gameObject);
        }
    }
    public void Restart()
    {
        ClearEnemies();
        ClearBullets();
        KillScore = 0;
        Ended = false;
        _bossStarted = false;
        _boss = null;
        _endPanel.SetActive(false);
        _bossPanel.SetActive(false);
        _player.ResetPlayer();
        UpdatePlayerHud(_player.Health);
        UpdateScore();
        _nextSpawn = Time.time + 1f;
    }
    private void OnDestroy()
    {
        if (_player != null && _player.Health != null)
        {
            _player.Health.Died -= OnPlayerDied;
            _player.Health.Changed -= UpdatePlayerHud;
        }
        if (_restartButton != null) _restartButton.onClick.RemoveListener(Restart);
    }
}
