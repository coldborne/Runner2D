using UnityEngine;

public class ScoreCounter : MonoBehaviour
{
    private int _score;

    public void Init()
    {
        _score = 0;
    }

    public void Increase(int amount)
    {
        _score += amount;
        Debug.Log("Score: " + _score);
    }

    public int GetScore()
    {
        return _score;
    }
}
