using System;

namespace SOLID_ISP.PrinterExample
{
    public class Document
    {
        public string Content { get; set; } = "";
        public string Title { get; set; } = "";
    }

    // ❌ BAD: Fat interface with all possible operations
    namespace BadExample
    {
        public interface IMultiFunctionDevice
        {
            void Print(Document document);
            void Scan(Document document);
            void Fax(Document document);
            void Copy(Document document);
            void Email(Document document);
        }

        public class AllInOnePrinter : IMultiFunctionDevice
        {
            public void Print(Document document)
            {
                Console.WriteLine($"  → Printing: {document.Title}");
            }

            public void Scan(Document document)
            {
                Console.WriteLine($"  → Scanning: {document.Title}");
            }

            public void Fax(Document document)
            {
                Console.WriteLine($"  → Faxing: {document.Title}");
            }

            public void Copy(Document document)
            {
                Console.WriteLine($"  → Copying: {document.Title}");
            }

            public void Email(Document document)
            {
                Console.WriteLine($"  → Emailing: {document.Title}");
            }
        }

        // ISP VIOLATION: Simple printer forced to implement all methods
        public class SimplePrinter : IMultiFunctionDevice
        {
            public void Print(Document document)
            {
                Console.WriteLine($"  → Printing: {document.Title}");
            }

            // This printer can't do these operations!
            public void Scan(Document document)
            {
                throw new NotSupportedException("This printer cannot scan");
            }

            public void Fax(Document document)
            {
                throw new NotSupportedException("This printer cannot fax");
            }

            public void Copy(Document document)
            {
                throw new NotSupportedException("This printer cannot copy");
            }

            public void Email(Document document)
            {
                throw new NotSupportedException("This printer cannot email");
            }
        }
    }

    // ✅ GOOD: Segregated interfaces by capability
    namespace GoodExample
    {
        public interface IPrinter
        {
            void Print(Document document);
        }

        public interface IScanner
        {
            void Scan(Document document);
        }

        public interface IFax
        {
            void Fax(Document document);
        }

        public interface ICopier
        {
            void Copy(Document document);
        }

        public interface IEmailer
        {
            void Email(Document document);
        }

        // Simple printer only implements what it supports
        public class SimplePrinter : IPrinter
        {
            public void Print(Document document)
            {
                Console.WriteLine($"  → Printing: {document.Title}");
            }
        }

        // All-in-one implements all interfaces
        public class AllInOnePrinter : IPrinter, IScanner, IFax, ICopier, IEmailer
        {
            public void Print(Document document)
            {
                Console.WriteLine($"  → Printing: {document.Title}");
            }

            public void Scan(Document document)
            {
                Console.WriteLine($"  → Scanning: {document.Title}");
            }

            public void Fax(Document document)
            {
                Console.WriteLine($"  → Faxing: {document.Title}");
            }

            public void Copy(Document document)
            {
                Console.WriteLine($"  → Copying: {document.Title}");
            }

            public void Email(Document document)
            {
                Console.WriteLine($"  → Emailing: {document.Title}");
            }
        }

        // Printer-Scanner combo
        public class PrinterScanner : IPrinter, IScanner
        {
            public void Print(Document document)
            {
                Console.WriteLine($"  → Printing: {document.Title}");
            }

            public void Scan(Document document)
            {
                Console.WriteLine($"  → Scanning: {document.Title}");
            }
        }
    }

    public static class PrinterDemo
    {
        public static void RunBadExample()
        {
            Console.WriteLine("\n❌ BAD Example - Fat Interface:");
            Console.WriteLine("All printers forced to implement all operations\n");

            var doc = new Document { Title = "Report.pdf", Content = "..." };

            BadExample.IMultiFunctionDevice simple = new BadExample.SimplePrinter();
            Console.WriteLine("Simple Printer:");
            simple.Print(doc);

            try
            {
                simple.Scan(doc); // Will throw exception!
            }
            catch (NotSupportedException ex)
            {
                Console.WriteLine($"  ❌ ERROR: {ex.Message}");
            }

            Console.WriteLine("\n⚠️  Problem: SimplePrinter forced to implement methods it doesn't support!");
        }

        public static void RunGoodExample()
        {
            Console.WriteLine("\n✅ GOOD Example - Segregated Interfaces:");
            Console.WriteLine("Each printer implements only what it supports\n");

            var doc = new Document { Title = "Report.pdf", Content = "..." };

            Console.WriteLine("Simple Printer (IPrinter only):");
            GoodExample.IPrinter simple = new GoodExample.SimplePrinter();
            simple.Print(doc);

            Console.WriteLine("\nPrinter-Scanner (IPrinter + IScanner):");
            var printerScanner = new GoodExample.PrinterScanner();
            printerScanner.Print(doc);
            printerScanner.Scan(doc);

            Console.WriteLine("\nAll-In-One (All interfaces):");
            var allInOne = new GoodExample.AllInOnePrinter();
            allInOne.Print(doc);
            allInOne.Scan(doc);
            allInOne.Fax(doc);

            Console.WriteLine("\n✓ No forced implementations! Each device implements only its capabilities.");
        }
    }
}
