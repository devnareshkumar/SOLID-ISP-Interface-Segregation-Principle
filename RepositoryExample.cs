using System;
using System.Collections.Generic;
using System.Linq;

namespace SOLID_ISP.RepositoryExample
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
    }

    // ❌ BAD: Fat repository interface with everything
    namespace BadExample
    {
        public interface IRepository<T>
        {
            T GetById(int id);
            IEnumerable<T> GetAll();
            void Add(T entity);
            void Update(T entity);
            void Delete(int id);
            void BulkInsert(IEnumerable<T> entities);
            void BulkDelete(IEnumerable<int> ids);
            IEnumerable<T> Search(string query);
            void ExecuteStoredProcedure(string procedureName, params object[] parameters);
        }

        // ISP VIOLATION: Report repository forced to implement write operations
        public class ReportRepository : IRepository<Product>
        {
            private readonly List<Product> _data = new()
            {
                new Product { Id = 1, Name = "Laptop", Price = 1200 },
                new Product { Id = 2, Name = "Mouse", Price = 25 }
            };

            // Reports are read-only, but these are forced
            public Product GetById(int id) => _data.FirstOrDefault(p => p.Id == id) ?? new Product();
            public IEnumerable<Product> GetAll() => _data;
            public IEnumerable<Product> Search(string query) => 
                _data.Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase));

            // These shouldn't exist for read-only reports!
            public void Add(Product entity) => throw new NotSupportedException("Reports are read-only");
            public void Update(Product entity) => throw new NotSupportedException("Reports are read-only");
            public void Delete(int id) => throw new NotSupportedException("Reports are read-only");
            public void BulkInsert(IEnumerable<Product> entities) => throw new NotSupportedException("Reports are read-only");
            public void BulkDelete(IEnumerable<int> ids) => throw new NotSupportedException("Reports are read-only");
            public void ExecuteStoredProcedure(string procedureName, params object[] parameters) => 
                throw new NotSupportedException("Reports are read-only");
        }
    }

    // ✅ GOOD: Segregated repository interfaces
    namespace GoodExample
    {
        public interface IReadRepository<T>
        {
            T GetById(int id);
            IEnumerable<T> GetAll();
            IEnumerable<T> Search(string query);
        }

        public interface IWriteRepository<T>
        {
            void Add(T entity);
            void Update(T entity);
            void Delete(int id);
        }

        public interface IBulkRepository<T>
        {
            void BulkInsert(IEnumerable<T> entities);
            void BulkDelete(IEnumerable<int> ids);
        }

        public interface IStoredProcedureRepository
        {
            void ExecuteStoredProcedure(string procedureName, params object[] parameters);
        }

        // Full repository with all operations
        public class ProductRepository : IReadRepository<Product>, IWriteRepository<Product>, IBulkRepository<Product>
        {
            private readonly List<Product> _data = new();

            public Product GetById(int id) => _data.FirstOrDefault(p => p.Id == id) ?? new Product();
            public IEnumerable<Product> GetAll() => _data;
            public IEnumerable<Product> Search(string query) => 
                _data.Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase));

            public void Add(Product entity)
            {
                _data.Add(entity);
                Console.WriteLine($"  → Added: {entity.Name}");
            }

            public void Update(Product entity)
            {
                Console.WriteLine($"  → Updated: {entity.Name}");
            }

            public void Delete(int id)
            {
                var product = _data.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    _data.Remove(product);
                    Console.WriteLine($"  → Deleted: {product.Name}");
                }
            }

            public void BulkInsert(IEnumerable<Product> entities)
            {
                _data.AddRange(entities);
                Console.WriteLine($"  → Bulk inserted {entities.Count()} products");
            }

            public void BulkDelete(IEnumerable<int> ids)
            {
                Console.WriteLine($"  → Bulk deleted {ids.Count()} products");
            }
        }

        // Read-only repository for reports
        public class ReportRepository : IReadRepository<Product>
        {
            private readonly List<Product> _data = new()
            {
                new Product { Id = 1, Name = "Laptop", Price = 1200 },
                new Product { Id = 2, Name = "Mouse", Price = 25 },
                new Product { Id = 3, Name = "Keyboard", Price = 75 }
            };

            public Product GetById(int id) => _data.FirstOrDefault(p => p.Id == id) ?? new Product();
            public IEnumerable<Product> GetAll() => _data;
            public IEnumerable<Product> Search(string query) => 
                _data.Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase));
        }
    }

    public static class RepositoryDemo
    {
        public static void RunBadExample()
        {
            Console.WriteLine("\n❌ BAD Example - Fat Repository Interface:");
            Console.WriteLine("Read-only repository forced to implement write operations\n");

            BadExample.IRepository<Product> repo = new BadExample.ReportRepository();

            Console.WriteLine("Reading data (works fine):");
            var products = repo.GetAll();
            foreach (var p in products)
            {
                Console.WriteLine($"  - {p.Name}: ${p.Price}");
            }

            Console.WriteLine("\nAttempting to add product:");
            try
            {
                repo.Add(new Product { Id = 3, Name = "Keyboard", Price = 75 });
            }
            catch (NotSupportedException ex)
            {
                Console.WriteLine($"  ❌ ERROR: {ex.Message}");
            }

            Console.WriteLine("\n⚠️  Problem: Read-only repo forced to implement methods it can't support!");
        }

        public static void RunGoodExample()
        {
            Console.WriteLine("\n✅ GOOD Example - Segregated Repository Interfaces:");
            Console.WriteLine("Repositories implement only what they need\n");

            Console.WriteLine("Report Repository (IReadRepository only):");
            GoodExample.IReadRepository<Product> reportRepo = new GoodExample.ReportRepository();
            var products = reportRepo.GetAll();
            foreach (var p in products)
            {
                Console.WriteLine($"  - {p.Name}: ${p.Price}");
            }

            Console.WriteLine("\nProduct Repository (Read + Write + Bulk):");
            var productRepo = new GoodExample.ProductRepository();
            productRepo.Add(new Product { Id = 10, Name = "Monitor", Price = 300 });
            productRepo.Add(new Product { Id = 11, Name = "Webcam", Price = 80 });

            Console.WriteLine("\n✓ No forced implementations! Each repository implements only needed operations.");
        }
    }
}
