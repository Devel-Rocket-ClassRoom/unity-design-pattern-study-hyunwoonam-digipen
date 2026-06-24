using DesignPatterns.Factory;
using UnityEngine;

namespace DesignPatterns.Factory
{
    public class ConcreteFactoryC : Factory
    {
        /// Used to create a Prefab
        [SerializeField]
        private ProductC m_ProductPrefab;

        public override IProduct GetProduct(Vector3 position)
        {
            // Create a Prefab instance and get the product component
            GameObject newGo = Instantiate(m_ProductPrefab.gameObject, position, Quaternion.identity);
            ProductC newProduct = newGo.GetComponent<ProductC>();

            // Each product contains its own logic
            newProduct.Initialize();

            // Add any unique behavior to this factory
            newGo.name = newProduct.ProductName;
            Debug.Log(GetLog(newProduct));

            return newProduct;
        }
    }
}