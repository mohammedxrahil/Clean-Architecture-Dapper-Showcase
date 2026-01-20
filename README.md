# Enterprise Architecture Showcase (Dapper + Unit of Work)

This repository demonstrates a **clean, scalable architecture** for .NET Core applications using **Dapper** and the **Repository Pattern**.

## 🚀 Purpose
While my production projects (like *Assooq* and *NobleDecor*) prioritize rapid development with direct SQL implementation, this project showcases my ability to design **enterprise-grade systems** that are:
*   **Testable**: Logic is decoupled from database access.
*   **Maintainable**: Uses a generic repository to reduce boilerplate code.
*   **Transactional**: Implements the **Unit of Work** pattern to ensure data integrity across multiple operations.

## 🏗️ Architecture Overview

The solution follows a layered architecture:

1.  **Core**: Contains Interfaces (`IGenericRepository`, `IUnitOfWork`) and Domain Models.
2.  **Infrastructure**: Implements the interfaces using **Dapper** (`GenericRepository`, `UnitOfWork`).
3.  **API**: A thin presentation layer (Controllers) that delegates logic to Services.

## 💻 Tech Stack
*   **.NET 8.0**
*   **Dapper** (Micro-ORM for high performance)
*   **SQL Server**
*   **Dependency Injection**

## 🔑 Key Patterns Implemented

### 1. Generic Repository
Avoids repetitive SQL code for standard CRUD operations.
```csharp
public class GenericRepository<T> : IGenericRepository<T>
{
    // Automatically generates SQL based on the Type <T>
    public async Task<int> AddAsync(T entity) { ... }
}
```

### 2. Unit of Work
Manages database transactions. If any operation fails, the entire transaction rolls back.
```csharp
public void Commit()
{
    _transaction.Commit();
}
```

### 3. Clean Controllers
Controllers are minimal and only handle HTTP concerns.
```csharp
[HttpPost]
public async Task<IActionResult> Create(Customer customer)
{
    await _customerService.RegisterCustomerAsync(customer); // Logic is here, not in Controller
    return Ok();
}
```

---
*This code is a demonstration of architectural patterns and coding standards.*
