using System.Collections.Generic;
using System.Linq;
using LogisticsInventorySystem.Models;

namespace LogisticsInventorySystem.Repositories
{
    /// <summary>
    /// Репозиторий для управления данными об инвентаре на складе.
    /// </summary>
    public class InventoryRepository
    {
        private readonly List<Product> _products = new List<Product>();
        private int _nextId = 1;

        public InventoryRepository()
        {
            // Сделали названия товаров двуязычными (Испанский / Русский)
            AddProduct("Caja de Cartón / Коробка Картонная", 120, 50);
            AddProduct("Film Estirable / Пленка Стретч", 15, 20); 
            AddProduct("Palé de Madera / Деревянный Поддон", 200, 30);
        }

        public void AddProduct(string name, int stock, int minStock)
        {
            _products.Add(new Product(_nextId++, name, stock, minStock));
        }

        public List<Product> GetAllProducts()
        {
            return new List<Product>(_products);
        }

        public Product? GetProductById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }
    }
}