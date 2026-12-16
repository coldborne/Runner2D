using System;
using UnityEngine;

public class Game : MonoBehaviour
{
    [SerializeField] private GameViewer _gameViewer;
    [SerializeField] private LoadingZone[] _loadingZones;
    [SerializeField] private GameColor _gameColor;
    [SerializeField] private Loader _loader;
    [SerializeField] private Health _health;
    [SerializeField] private ScoreCounter _scoreCounter;
    [SerializeField] private Transform _productsTransform;

    private void Awake()
    {
        SetColors();
    }

    private void Start()
    {
        _gameViewer.ChangeHealth(_health.GetValue());
        _gameViewer.ChangeScore(_scoreCounter.GetScore());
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

    public void Restart()
    {
        foreach (Transform product in _productsTransform)
        {
            Destroy(product.gameObject);
        }

        _health.Init();
        _scoreCounter.Init();

        _gameViewer.HideDeathScreen();
        Time.timeScale = 1;
    }

    private void EndGame()
    {
        _gameViewer.ShowDeathScreen();
        Time.timeScale = 0;
    }

    private void IncreaseScore()
    {
        _scoreCounter.Increase(1);
        _gameViewer.ChangeScore(_scoreCounter.GetScore());
    }

    private void TakeDamage()
    {
        _health.Decriment();
        _gameViewer.ChangeHealth(_health.GetValue());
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
