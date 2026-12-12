using UnityEngine;

public class PlacementPresentation : MonoBehaviour
{
    [SerializeField] private SurvivalGame _game;
    [SerializeField] private SurvivalHealth _studentHealth;
    [SerializeField] private TMPro.TMP_Text _message;
    [SerializeField] private GameObject _bossPanel;
    [SerializeField] private GameObject _victoryDecoration;
    [SerializeField] private RectTransform[] _confetti;
    private float _nextMessage;
    private int _messageIndex;
    private bool _bossSeen;
    private bool _wasEnded;
    private readonly string[] _messages = { "Another assignment? Seriously?", "Internal marks deducted!", "Attendance below 75%!", "Placement season has begun!" };

    private void Start()
    {
        _studentHealth.Changed += OnEnergyChanged;
        ResetPresentation();
    }
    private void OnDestroy() { if (_studentHealth != null) _studentHealth.Changed -= OnEnergyChanged; }
    private void ResetPresentation()
    {
        _message.text = "Another assignment? Seriously?";
        _nextMessage = Time.time + 6f;
        _messageIndex = 1;
        _bossSeen = false;
        _victoryDecoration.SetActive(false);
    }
    private void OnEnergyChanged(SurvivalHealth health)
    {
        if (health.Current == health.Maximum) ResetPresentation();
        else { _message.text = health.Current <= 25 ? "Attendance below 75%!" : "Internal marks deducted!"; _nextMessage = Time.time + 5f; }
    }
    private void Update()
    {
        if (_game.Ended)
        {
            _victoryDecoration.SetActive(!_studentHealth.IsDead);
            _wasEnded = true;
            if (_victoryDecoration.activeSelf)
            {
                for (int i = 0; i < _confetti.Length; i++)
                {
                    float y = 160f - Mathf.Repeat(Time.time * (35f + i % 5 * 8f) + i * 31f, 340f);
                    _confetti[i].anchoredPosition = new Vector2(-340f + i * 23f + Mathf.Sin(Time.time * 2f + i) * 12f, y);
                    _confetti[i].localRotation = Quaternion.Euler(0, 0, Time.time * 75f + i * 37f);
                }
            }
            return;
        }
        if (_wasEnded) { _wasEnded = false; ResetPresentation(); }
        if (_bossPanel.activeSelf && !_bossSeen) { _bossSeen = true; _message.text = "Placement season has begun!"; _nextMessage = Time.time + 6f; }
        if (Time.time >= _nextMessage)
        {
            _message.text = _messages[_messageIndex % _messages.Length];
            _messageIndex++;
            _nextMessage = Time.time + 7f;
        }
    }
}
