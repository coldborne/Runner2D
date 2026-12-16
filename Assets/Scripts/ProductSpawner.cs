using System.Collections;
using UnityEngine;

public class ProductSpawner : MonoBehaviour
{
    [SerializeField] private Product _productPrefab;
    [SerializeField] private SpawnZone _spawnZone;

    [SerializeField] private Transform _productsTransform;

    [SerializeField] private GameColor _gameColor;

    [SerializeField] private float _spawnDelay = 1f;

    private WaitForSeconds _waitForSeconds;
    private bool _isSpawning = true;

    private void Awake()
    {
        _waitForSeconds = new WaitForSeconds(_spawnDelay);
    }

    private IEnumerator Start()
    {
        while (_isSpawning)
        {
            Vector2 spawnPosition = _spawnZone.GetRandomPosition();
            SpawnProduct(spawnPosition);

            yield return _waitForSeconds;
        }
    }

    public void SpawnProduct(Vector2 position)
    {
        Product product = Instantiate(_productPrefab, position, Quaternion.identity, _productsTransform);

        SpriteRenderer spriteRenderer = product.GetComponent<SpriteRenderer>();
        spriteRenderer.color = _gameColor.GetColor(Random.Range(0, _gameColor.GetColorCount()));
    }  
}
