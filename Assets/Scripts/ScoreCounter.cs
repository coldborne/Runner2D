using UnityEngine;

public class ScoreCounter : MonoBehaviour
{
    private int _score;

    public void Increase(int amount)
    {
        _score += amount;
        Debug.Log("Score: " + _score);
    }
}
