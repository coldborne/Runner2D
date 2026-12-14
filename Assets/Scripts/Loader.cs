using System;
using UnityEngine;

public class Loader : MonoBehaviour
{
    public event Action ProductLoaded;
    public event Action ProductLoadFailed;

    public void TryLoad(Product product, LoadingZone loadingZone)
    {
        Debug.Log($"Product color: {product.GetColor()}, Loading zone color: {loadingZone.GetColor()}");
        
        if (loadingZone.GetColor() == product.GetColor())
        {
            Debug.Log("Product loaded successfully!");
            ProductLoaded?.Invoke();
        }
        else
        {
            Debug.Log("Product color does not match the loading zone color.");
            ProductLoadFailed?.Invoke();
        }

        Destroy(product.gameObject);
    }
}
