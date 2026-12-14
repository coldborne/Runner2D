using UnityEngine;

public class Game : MonoBehaviour
{
    [SerializeField] private GameViewer _gameViewer;
    [SerializeField] private LoadingZone[] _loadingZones;
    [SerializeField] private GameColor _gameColor;
    [SerializeField] private Loader _loader;
    [SerializeField] private Health _health;
    [SerializeField] private ScoreCounter _scoreCounter;

    private void Awake()
    {
        SetColors();
    }

    private void OnEnable()
    {
        _loader.ProductLoaded += IncreaseScore;
        _loader.ProductLoadFailed += TakeDamage;

        _health.Died += EndGame;
    }

    private void OnDisable()
    {
        _loader.ProductLoaded -= IncreaseScore;
        _loader.ProductLoadFailed -= TakeDamage;

        _health.Died -= EndGame;
    }

    private void EndGame()
    {
        _gameViewer.ShowDeathScreen();
        Time.timeScale = 0;
    }

    private void IncreaseScore()
    {
        _scoreCounter.Increase(1);
    }

    private void TakeDamage()
    {
        _health.Decriment();
    }

    private void SetColors()
    {
        int index = 0;

        foreach (LoadingZone loadingZone in _loadingZones)
        {
            SpriteRenderer spriteRenderer = loadingZone.GetComponent<SpriteRenderer>();
            spriteRenderer.color = _gameColor.GetColor(index % _gameColor.GetColorCount());
            index++;
        }
    }
}
