using System;
using TMPro;
using UnityEngine;

public class GameViewer : MonoBehaviour
{
    [SerializeField] private RectTransform _deathPanel;
    [SerializeField] private RectTransform _hudPanel;
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _healthText;

    public void ChangeScore(int score)
    {
        _scoreText.text = score.ToString();
    }

    public void ChangeHealth(int health)
    {
        _healthText.text = health.ToString();
    }

    public void ShowDeathScreen()
    {
        _deathPanel.gameObject.SetActive(true);
        _hudPanel.gameObject.SetActive(false);
    }

    public void HideDeathScreen()
    {
        _deathPanel.gameObject.SetActive(false);
        _hudPanel.gameObject.SetActive(true);
    }
}
