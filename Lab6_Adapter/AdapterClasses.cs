using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6_Adapter
{
    // Інтерфейс адаптера
    public interface IDataAdapter
    {
        List<Product> GetData();
    }

    // Імітація бази даних MySQL
    public class MySQLDatabase
    {
        public List<MySQLRow> ReadMySQLData()
        {
            return new List<MySQLRow>
            {
                new MySQLRow(1, "Ноутбук", 25000m, 5),
                new MySQLRow(2, "Комп'ютерна миша", 650m, 20),
                new MySQLRow(3, "Клавіатура", 1200m, 12),
                new MySQLRow(4, "Монітор", 8500m, 7),
                new MySQLRow(5, "Навушники", 1800m, 15)
            };
        }
    }

    // Формат запису MySQL
    public class MySQLRow
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int AvailableQuantity { get; set; }

        public MySQLRow(int id, string name, decimal price, int quantity)
        {
            ProductId = id;
            ProductName = name;
            UnitPrice = price;
            AvailableQuantity = quantity;
        }
    }

    // Імітація бази даних MongoDB
    public class MongoDBDatabase
    {
        public List<MongoDocument> ReadMongoData()
        {
            return new List<MongoDocument>
            {
                new MongoDocument("101", "Смартфон", 18000m, 8),
                new MongoDocument("102", "Планшет", 12000m, 6),
                new MongoDocument("103", "Зарядний пристрій", 500m, 30),
                new MongoDocument("104", "Флешка", 350m, 25),
                new MongoDocument("105", "Вебкамера", 2100m, 9)
            };
        }
    }

    // Формат документа MongoDB
    public class MongoDocument
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public decimal Cost { get; set; }
        public int Stock { get; set; }

        public MongoDocument(string id, string title, decimal cost, int stock)
        {
            Id = id;
            Title = title;
            Cost = cost;
            Stock = stock;
        }
    }

    // Адаптер для MySQL
    public class MySQLAdapter : IDataAdapter
    {
        private readonly MySQLDatabase database;

        public MySQLAdapter(MySQLDatabase database)
        {
            this.database = database;
        }

        public List<Product> GetData()
        {
            var rows = database.ReadMySQLData();
            var products = new List<Product>();

            foreach (var row in rows)
            {
                products.Add(new Product
                {
                    Id = row.ProductId,
                    Name = row.ProductName,
                    Price = row.UnitPrice,
                    Quantity = row.AvailableQuantity
                });
            }

            return products;
        }
    }

    // Адаптер для MongoDB
    public class MongoDBAdapter : IDataAdapter
    {
        private readonly MongoDBDatabase database;

        public MongoDBAdapter(MongoDBDatabase database)
        {
            this.database = database;
        }

        public List<Product> GetData()
        {
            var documents = database.ReadMongoData();
            var products = new List<Product>();

            foreach (var document in documents)
            {
                products.Add(new Product
                {
                    Id = int.Parse(document.Id),
                    Name = document.Title,
                    Price = document.Cost,
                    Quantity = document.Stock
                });
            }

            return products;
        }
    }

    // Основний клас програми
    public class ApplicationService
    {
        private IDataAdapter adapter;

        public ApplicationService(IDataAdapter adapter)
        {
            this.adapter = adapter;
        }

        public void SetAdapter(IDataAdapter newAdapter)
        {
            adapter = newAdapter;
        }

        public List<Product> DisplayData()
        {
            return adapter.GetData();
        }
    }
}
