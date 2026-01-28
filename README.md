# 🚀 Stacher Framework

**A high-performance, annotation-driven backend framework with explicit control and zero hidden magic**

Stacher is a **minimal, fast, and opinionated API framework** designed for developers who want:

- full control over infrastructure usage  
- predictable performance  
- clean, long-term maintainable architecture  

— without the complexity and overhead of traditional MVC frameworks.

---

## ✨ Why Stacher?

Stacher was built to eliminate common backend pain points:

- Heavy frameworks with complex lifecycles
- Slow startup times
- Implicit dependency injection
- Hidden runtime behavior
- Manual endpoint registration
- Tight coupling between business logic and infrastructure

**Stacher removes all of that.**

---

## 🧠 Core Philosophy

1. **Explicit over magic**
2. **Zero manual registration**
3. **One response format for all APIs**
4. **Reflection only at startup**
5. **No runtime scanning**
6. **Clear separation of concerns**
7. **Fast by default**
8. **Framework core is written once and never touched again**

---

## 🏗️ Architecture

HTTP Request → Bootstrap → Router → Endpoint → Response → JSON

---

## 📁 Project Structure

backend/
- core/        Framework internals  
- endpoints/   Application APIs  
- adapter/     Infrastructure plugins  
- database/    Plain models (optional)  
- utility/     Helpers  
- config/      Configuration  

---

## 🔌 Endpoint Example

```csharp
public class Auth : EndpointBase
{
    [Endpoint("/login", Method = "POST")]
    public Task<Response> login(Context ctx)
    {
        return Task.FromResult(Response.Ok(null, "Login successful"));
    }
}
```

---

## 📦 Response Contract

```json
{
  "status": 200,
  "data": null,
  "msg": "Success"
}
```

---

## 🔌 Adapter System

Adapters are plugins. They are auto-loaded but never auto-injected.

```csharp
var db = AdapterContext.Use<Adapter>("db", "pgsql");
```

---

## ⚙️ Configuration

All configuration lives in `config/` and is loaded once at startup.

---

## 🔐 Error Handling

Infrastructure errors are handled by adapters and converted to safe HTTP responses by the router.

---

## 🛣️ Roadmap

- Source generators
- OpenAPI export
- Auth helpers
- Rate limiting
- External plugin loading

---

## 🧠 Final Thought

**Stacher is for developers who want control, clarity, and speed.**

# TIPS
EF Core Reverse Engineering (Scaffolding) — used as a *dev-time tool only***

## 🏆 WHY THIS IS THE BEST FIT FOR STACHER

Your framework values:

* explicit SQL
* no runtime magic
* predictable performance
* clean separation of concerns

EF Core **scaffolding** gives you exactly one thing you want:

👉 **Accurate C# models generated from the database schema**

…and nothing else.

You throw away the rest.

---

## ❌ WHY OTHER OPTIONS ARE WORSE

### ❌ Runtime “dynamic model loading”

* Requires reflection + emit
* Breaks predictability
* Hard to version
* Bad for production frameworks

### ❌ Custom scaffold generator (pg-generator, templates)

* You must maintain it
* Edge cases (types, nullability, enums)
* Reinventing a solved problem

### ❌ Dapper / CodeSmith tools

* Paid / legacy
* Overkill
* Still less accurate than EF’s schema reader

---

## ✅ EF CORE SCAFFOLDING — THE *RIGHT* WAY TO USE IT

You use it like a **compiler**, not a framework.

### 🔹 What you use

* Database schema reader
* Type mapping (Postgres → C#)
* Nullability inference
* Index / PK awareness

### 🔹 What you ignore

* DbContext runtime
* Change tracking
* LINQ
* Migrations
* EF pipeline

---

## 🧠 STACHER-STYLE WORKFLOW (IMPORTANT)

```
PostgreSQL schema
   ↓
EF Core scaffold (dev-time)
   ↓
database/Models/*.cs   ✅ keep
Generated DbContext    ❌ delete
   ↓
Write your own DbContext (Stacher)
   ↓
Endpoints use DbContext
```

EF is just a **schema → C# translator**.

---

## 🛠️ EXACT COMMAND YOU SHOULD USE
```bash
dotnet remove package Microsoft.EntityFrameworkCore
dotnet remove package Microsoft.EntityFrameworkCore.Relational
dotnet remove package Microsoft.EntityFrameworkCore.Design
dotnet remove package Npgsql.EntityFrameworkCore.PostgreSQL
```

---

### 2️⃣ Reinstall with **EXACT SAME VERSION**

Pick **one version**.
Let’s use **10.0.2** since that’s what your error shows.

```bash
dotnet add package Microsoft.EntityFrameworkCore --version 10.0.2
dotnet add package Microsoft.EntityFrameworkCore.Relational --version 10.0.2
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.2
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 10.0.2
```

⚠️ Do **not** use `10.*`

---

### 3️⃣ Align `dotnet-ef` tool

```bash
dotnet tool update --global dotnet-ef --version 10.0.2
```

Verify:

```bash
dotnet ef --version
```

Must output:

```
10.0.2
```

---

### 4️⃣ Clean everything (important)

```bash
dotnet clean
dotnet restore
```

Optional but recommended:

```bash
rm -rf bin obj
```

---

### 5️⃣ Run scaffold again

```bash
dotnet ef dbcontext scaffold \
  "Host=localhost;Database=root;Username=root;Password=password" \
  Npgsql.EntityFrameworkCore.PostgreSQL \
  --output-dir database/Models \
  --context-dir /tmp/ignore \
  --no-onconfiguring \
  --no-pluralize
```

✅ This **will work**.

---

## 🔍 Why EF 10 is extra strict

EF Core 10:

* Removed many **internal relational services**
* Providers compiled for 9.x or early previews **will crash**
* Design-time is more sensitive than runtime

So version drift = instant explosion 💣

---

## 🧠 Pro tip (for Stacher / high-perf setup)

For your **Stacher-style framework**:

* Scaffold once
* Remove `Microsoft.EntityFrameworkCore.Design` afterward
* Keep runtime clean & slim
* No DI needed for DbContext if you control lifecycle manually

I can show you:

* ⚡ EF Core 10 **no-DI DbContext**
* 🐘 Ultra-fast Npgsql pooling
* 🧱 Clean separation from your micro-runtime

Say the word 😄
