using UnityEngine;

public class Product : MonoBehaviour
{
    private Color _color;

    private void Start()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        _color = spriteRenderer.color;
    }

    public Color GetColor()
    {
        return _color;
    }
}
