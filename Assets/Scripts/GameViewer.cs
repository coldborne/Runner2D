using UnityEngine;

public class GameViewer : MonoBehaviour
{
    [SerializeField] private RectTransform _deathPanel;

    public void ShowDeathScreen()
    {
        _deathPanel.gameObject.SetActive(true);
    }
}
