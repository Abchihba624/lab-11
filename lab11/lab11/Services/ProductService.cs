using lab11.Models;
using System.Xml.Linq;

namespace SimpleWebApi.Services;

public class ProductService
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Ноутбук", Description = "Игровой ноутбук", Price = 50000, Stock = 10 },
        new Product { Id = 2, Name = "Мышь", Description = "Беспроводная мышь", Price = 1500, Stock = 25 },
        new Product { Id = 3, Name = "Клавиатура", Description = "Механическая клавиатура", Price = 3000, Stock = 15 }
    };

    private int _nextId = 4;

    // Получить все продукты
    public List<Product> GetAllProducts()
    {
        return _products;
    }

    // Получить продукт по ID
    public Product? GetProductById(int id)
    {
        return _products.FirstOrDefault(p => p.Id == id);
    }

    // Добавить новый продукт
    public Product AddProduct(Product product)
    {
        product.Id = _nextId++;
        _products.Add(product);
        return product;
    }

    // Обновить существующий продукт
    public bool UpdateProduct(int id, Product product)
    {
        var existingProduct = GetProductById(id);
        if (existingProduct == null)
            return false;

        existingProduct.Name = product.Name;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.Stock = product.Stock;

        return true;
    }

    // Удалить продукт
    public bool DeleteProduct(int id)
    {
        var product = GetProductById(id);
        if (product == null)
            return false;

        return _products.Remove(product);
    }
}