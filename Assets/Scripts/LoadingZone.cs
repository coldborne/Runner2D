using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class LoadingZone : MonoBehaviour
{
    [SerializeField] private Loader _loader;
    [SerializeField] private InputReader _inputReader;

    private Collider2D _collider;

    private Product _product;

    public bool HasProduct => _product != null;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
        _collider.isTrigger = true;
    }

    private void OnEnable()
    {
        _inputReader.LeftMouseButtonReleased += TryLoad;
    }

    private void TryLoad()
    {
        Debug.Log(HasProduct.ToString());

        if (HasProduct)
        {
            _loader.TryLoad(_product, this);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Product product))
        {
            _product = product;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out Product product) && product == _product)
        {
            _product = null;
        }
    }

    public Product GetProduct()
    {
        return _product;
    }

    public Color GetColor()
    {
        return GetComponent<SpriteRenderer>().color;
    }
}
