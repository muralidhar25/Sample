# Project Catalog API (Sample Code)

This repository contains a small but representative **ASP.NET Core Web API** sample that demonstrates my coding style, architecture approach, and use of enterprise development patterns.  

It showcases how I typically structure request models, MediatR handlers, and controllers when building scalable backend services.

---

## 📂 Project Structure
/src ├── Controllers │    └── ProjectCatalogController.cs ├── Handlers │    └── GetProjectCatalogCountHandlerService.cs ├── Models │    └── GetProjectCatalogCountRequestModel.cs
---

## 🚀 Features
- **MediatR Integration** → Clean separation of requests/handlers.
- **Unit of Work Pattern** → Repository abstraction for data access.
- **Async/Await** → Proper asynchronous programming for scalability.
- **Controller Layer** → API endpoint with logging, DI, filters, authorization.
- **Request Model** → Encapsulation of search and user-specific parameters.
- **Clean Coding Practices** → Consistent naming, comments, and layered architecture.

---

## 🧑‍💻 Code Highlights
1. **Controller**  
   - Provides a `/ProjectCatalog/search` endpoint with paging, sorting, and sanitization.  
   - Uses `[Authorize]` and exception filters for robust API design.  

2. **Request Model**  
   - Strongly typed class implementing `IRequest<int>`.  
   - Encapsulates `SearchString` and `IsUserSpecificProject` flags.  

3. **Handler Service**  
   - Implements `IRequestHandler<GetProjectCatalogCountRequestModel, int>`.  
   - Retrieves counts either globally or user-specific.  
   - Demonstrates async LINQ operations (`Distinct().Count()`).  

---

## 🛠️ Technology Stack
- **.NET 8 / ASP.NET Core**
- **C# 12**
- **MediatR**
- **Dependency Injection**
- **Repository & Unit of Work Pattern**

---

## 📌 Purpose
This sample is for evaluation purposes only and reflects:
- My **programming style** (clean, testable, maintainable).
- My **experience in enterprise software** (healthcare, financial, and biotech domains).
- My **focus on scalability and clarity** when designing APIs.

---

## ▶️ Running the Project
1. Clone the repository
2. Run `dotnet restore`
3. Run `dotnet run` from the project root
4. Access the API at:
https://localhost:5001/ProjectCatalog/search
