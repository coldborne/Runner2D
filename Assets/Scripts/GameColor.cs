using UnityEngine;

public class GameColor : MonoBehaviour
{
    [SerializeField] private Color[] _colors;

    public int GetColorCount()
    {
        return _colors.Length;
    }
    
    public Color GetColor(int index)
    {
        if (index < 0 || index >= _colors.Length)
        {
            Debug.LogError("Invalid color index: " + index);
            return Color.white; // Return a default color if the index is invalid
        }

        return _colors[index];
    }
}
