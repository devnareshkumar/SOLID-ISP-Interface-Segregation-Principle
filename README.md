# SOLID-ISP-Interface-Segregation-Principle

This repository demonstrates the **Interface Segregation Principle (ISP)** - clients should not be forced to depend on interfaces they don't use.

## 🎯 What's Inside

This project contains **4 complete examples** demonstrating ISP violations and proper implementations:

1. **Worker Problem** - Human workers vs Robot workers
2. **Printer Problem** - Multi-function devices vs simple printers
3. **Repository Anti-Pattern** - Fat repository interfaces
4. **Authentication Service Problem** - Monolithic auth interfaces

## 🚀 How to Run

```bash
dotnet build
dotnet run
```

Each demo shows:
- ❌ **BAD Example:** Fat interfaces forcing unnecessary implementations
- ✅ **GOOD Example:** Lean, focused interfaces (role-based)

## 📚 Key Concepts Demonstrated

- ✅ Small, focused interfaces > One large interface
- ✅ Role-based interface design
- ✅ Clients only depend on methods they actually use
- ✅ No forced NotImplementedException
- ✅ Better testability and maintainability

## 📖 Article Series

This code accompanies the SOLID Principles article series on C# Corner.

**Author:** Naresh Kumar Katta  
**Platform:** C# Corner  
**Article:** Interface Segregation Principle (ISP) in C#
