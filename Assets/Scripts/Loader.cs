using UnityEngine;

public class Loader : MonoBehaviour
{
    public void TryLoad(Product product)
    {
        Destroy(product.gameObject);
    }
}
