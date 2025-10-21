using System;
using SOLID_ISP.WorkerExample;
using SOLID_ISP.PrinterExample;
using SOLID_ISP.RepositoryExample;
using SOLID_ISP.AuthenticationExample;

namespace SOLID_ISP
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("============================================");
            Console.WriteLine("SOLID - Interface Segregation Principle (ISP)");
            Console.WriteLine("No Client Should Depend on Methods It Doesn't Use");
            Console.WriteLine("============================================");

            Console.WriteLine("\n\n=== Example 1: The Worker Problem ===");
            WorkerDemo.RunBadExample();
            WorkerDemo.RunGoodExample();

            Console.WriteLine("\n\n=== Example 2: The Printer Problem ===");
            PrinterDemo.RunBadExample();
            PrinterDemo.RunGoodExample();

            Console.WriteLine("\n\n=== Example 3: Repository Anti-Pattern ===");
            RepositoryDemo.RunBadExample();
            RepositoryDemo.RunGoodExample();

            Console.WriteLine("\n\n=== Example 4: Authentication Service Problem ===");
            AuthenticationDemo.RunBadExample();
            AuthenticationDemo.RunGoodExample();

            Console.WriteLine("\n\n============================================");
            Console.WriteLine("ISP Summary:");
            Console.WriteLine("============================================");
            Console.WriteLine("✓ Many small interfaces > One large interface");
            Console.WriteLine("✓ Clients depend only on methods they use");
            Console.WriteLine("✓ No NotImplementedException in implementations");
            Console.WriteLine("✓ Role-based interface design");
            Console.WriteLine("✓ Better testability and maintainability");
            Console.WriteLine("✓ Reduced coupling between components");
            Console.WriteLine("============================================\n");
        }
    }
}
