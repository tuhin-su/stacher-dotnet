
# 🚀 Stacher Framework

**A high-performance, annotation-driven API framework with explicit control and zero hidden magic**

Stacher is a **minimal, fast, and opinionated backend framework** designed for developers who want:

* full control over infrastructure usage
* predictable performance
* clean, long-term maintainable architecture

— without the overhead of traditional MVC frameworks.

---

## ✨ Why Stacher?

Stacher was built to eliminate common backend pain points:

* Heavy frameworks with complex lifecycles
* Slow startup times
* Implicit dependency injection
* Hidden runtime behavior
* Manual endpoint registration
* Tight coupling between business logic and infrastructure

**Stacher removes all of that.**

---

## 🧠 Core Philosophy

Stacher is built on **non-negotiable principles**:

1. **Explicit over magic**
2. **Zero manual registration**
3. **One response format for all APIs**
4. **Reflection only at startup**
5. **No runtime scanning**
6. **Clear separation of concerns**
7. **Fast by default**
8. **Framework core is written once and never touched again**

If a feature violates these principles, it does not belong in the core.

---

## 🏗️ High-Level Architecture

```
HTTP Request
   ↓
Bootstrap (single entry point)
   ↓
Router (O(1) lookup)
   ↓
Endpoint Method
   ↓
Unified Response
   ↓
JSON Output
```

### What this means

* No controllers
* No middleware chains
* No implicit DI
* No attribute routing per request
* No session state
* No hidden behavior

---

## 📁 Project Structure

```
backend/
├── core/        # Framework internals (written once, rarely changed)
├── endpoints/   # Developer-defined APIs
├── adapter/     # Drop-in infrastructure adapters (plugins)
├── database/    # Models, DTOs
├── utility/     # Helpers (JWT, Hash, Validation)
├── config/      # Application configuration
```

### Responsibility Split

* **core** → framework authors only
* **endpoints** → application developers
* **adapter** → infrastructure / driver plugins

---

## 🔌 Endpoint System (`@endpoint` style)

Stacher uses **annotation-style endpoint definitions**.

### Example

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

### Key Benefits

* Multiple endpoints per class
* Explicit public API contract
* No controller classes
* No manual registration
* Auto-discovered once at startup

---

## 📦 Unified Response Contract (Mandatory)

Every endpoint **must** return a `Response`.

```json
{
  "status": 200,
  "data": null,
  "msg": "Success"
}
```

### Why this matters

* Consistent client handling
* Easy logging and tracing
* Stable API contracts
* Easier monitoring and versioning

---

## 🔌 Adapter System (Plugin-Style, Auto-Loaded)

### Core Rule (Very Important)

> **Adapters are auto-loaded by inheritance,
> but NEVER auto-injected.**

* Core does not know which adapters exist
* Core never changes when new drivers are added
* Developers explicitly opt-in to adapters they need

---

### Adapter Design

Every adapter:

* Extends the core `Adapter` base class
* Declares its **type** and **name**
* Is automatically discovered at startup

```csharp
public class PgsqlAdapter : Adapter
{
    public override string Type => "db";
    public override string Name => "pgsql";
}
```

Just dropping this file into `adapter/` is enough.

✔ No registration
✔ No wiring
✔ No core changes

---

### Using Adapters (Explicit, Manual)

Adapters are **not injected automatically**.

Developers explicitly request them when needed:

```csharp
var db = AdapterContext.Use<Adapter>("db", "pgsql");
```

This ensures:

* No hidden dependencies
* No unused infrastructure
* Clear intent in code
* Predictable execution

---

## ⚙️ Configuration

All configuration lives in `config/` and is loaded once at startup.

Example:

```json
{
  "database": {
    "driver": "pgsql"
  }
}
```

Changing drivers requires **no code changes**.

---

## ⚡ Performance Model

### What Stacher Does

* Reflection only once (startup)
* In-memory route table (O(1))
* Async I/O
* No DI container
* No middleware chains

### What Stacher Avoids

* Runtime scanning
* Implicit dependency injection
* Attribute routing per request
* Global mutable state

**Result:** predictable, low-latency execution.

---

## 🔐 Security Principles

* Routes are immutable after startup
* No exposure of internal class names
* Centralized request dispatch
* Smaller attack surface by design

Security is enforced in **core**, not scattered across endpoints.

---

## 👩‍💻 Developer Guidelines

### Do

* Write small, focused endpoints
* Always return `Response`
* Explicitly request adapters when needed
* Keep business logic inside endpoints
* Add helpers in `utility`

### Don’t

* Modify core framework code
* Assume adapters exist automatically
* Return raw objects
* Add runtime magic
* Introduce global state

---

## ✅ When to Use Stacher

* Microservices
* Internal APIs
* SaaS backends
* High-throughput systems
* API gateways
* Startup backends
* College projects that must scale to production

---

## ❌ When Not to Use Stacher

* Full MVC web applications
* Server-side rendered UIs
* UI-heavy frameworks
* Systems requiring runtime plugin hot-loading

---

## 🛣️ Roadmap (Core-Safe)

Planned **without breaking core principles**:

* Source generators (remove reflection)
* OpenAPI export
* Auth & RBAC helpers
* Rate limiting
* External adapter DLL loading
* Gateway mode

---

## 🧠 Final Thought

> **Stacher is a framework for developers who want control, clarity, and speed.**
> Core is stable.
> Everything else is replaceable.


# Create a Adepter

Create:

```
adapter/PgsqlAdapter.cs
```

That:

* extends `Adapter`
* reads config
* opens PostgreSQL connection
* exposes DB methods
* works immediately after restart

---

# 1️⃣ CONFIG (FIRST)

You already have `config/application.json`.

Update it like this 👇

📄 **`backend/config/application.json`**

```json
{
  "database": {
    "driver": "pgsql",
    "host": "localhost",
    "port": 5432,
    "name": "testdb",
    "user": "postgres",
    "password": "postgres",
    "ssl": false
  }
}
```

🔒 Rule

* **Adapter reads config**
* Core never cares what’s inside

---

# 2️⃣ INSTALL POSTGRES CLIENT LIBRARY

From `backend/`:

```bash
dotnet add package Npgsql
```

This is the **official PostgreSQL driver**.

---

# 3️⃣ CREATE THE ADAPTER FILE

📄 **`backend/adapter/PgsqlAdapter.cs`**

```csharp
using Core;
using Npgsql;
using System.Reflection;

namespace Adapter;

public class PgsqlAdapter : Adapter
{
    public override string Type => "db";
    public override string Name => "pgsql";

    private readonly string _connectionString;

    public PgsqlAdapter()
    {
        var db = Config.Get("application").GetProperty("database");

        var host = db.GetProperty("host").GetString();
        var port = db.GetProperty("port").GetInt32();
        var name = db.GetProperty("name").GetString();
        var user = db.GetProperty("user").GetString();
        var pass = db.GetProperty("password").GetString();
        var ssl  = db.GetProperty("ssl").GetBoolean();

        _connectionString =
            $"Host={host};Port={port};Database={name};Username={user};Password={pass};SslMode={(ssl ? "Require" : "Disable")}";
    }

    // ---------- PUBLIC API ----------

    public async Task<T?> QueryOne<T>(string sql, params object[] args)
        where T : class, new()
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = BuildCommand(conn, sql, args);
        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return Map<T>(reader);
    }

    // ---------- INTERNAL HELPERS ----------

    private static NpgsqlCommand BuildCommand(
        NpgsqlConnection conn,
        string sql,
        object[] args)
    {
        var cmd = new NpgsqlCommand();
        cmd.Connection = conn;

        for (int i = 0; i < args.Length; i++)
        {
            var param = $"@p{i}";
            cmd.Parameters.AddWithValue(param, args[i]);
            sql = ReplaceFirst(sql, "?", param);
        }

        cmd.CommandText = sql;
        return cmd;
    }

    private static string ReplaceFirst(string text, string search, string replace)
    {
        var pos = text.IndexOf(search);
        if (pos < 0) return text;

        return text[..pos] + replace + text[(pos + search.Length)..];
    }

    private static T Map<T>(NpgsqlDataReader reader)
        where T : class, new()
    {
        var obj = new T();
        var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var prop in props)
        {
            if (!HasColumn(reader, prop.Name))
                continue;

            var val = reader[prop.Name];
            if (val is DBNull)
                continue;

            prop.SetValue(obj, val);
        }

        return obj;
    }

    private static bool HasColumn(NpgsqlDataReader reader, string name)
    {
        for (int i = 0; i < reader.FieldCount; i++)
        {
            if (reader.GetName(i).Equals(name, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }
}
```

🔥 This file alone is enough
🔥 No registration
🔥 No core change

---

# 4️⃣ AUTOLOAD CONFIRMATION

When you run:

```bash
dotnet run
```

Your `AdapterAutoloader` will automatically:

* discover `PgsqlAdapter`
* instantiate it
* register it as:

  ```
  Type = "db"
  Name = "pgsql"
  ```

---

# 5️⃣ USE IT IN AN ENDPOINT (MANUAL, EXPLICIT)

📄 **`endpoints/Auth.cs`**

```csharp
using Core;

namespace Endpoints;

public class Auth : EndpointBase
{
    [Endpoint("/login", Method = "GET")]
    public async Task<Response> login(Context ctx)
    {
        var db = AdapterContext.Use<Adapter>("db", "pgsql");

        var user = await ((dynamic)db).QueryOne<Database.Models.User>(
            "select * from users where email = ?",
            "test@test.com"
        );

        if (user == null)
            return Response.Fail("User not found");

        return Response.Ok(user, "Login success");
    }
}
```

✔ Adapter opt-in
✔ Explicit
✔ No magic

---

# 6️⃣ BUILD & RUN

```bash
dotnet clean
dotnet build
dotnet run
```

Test:

```bash
curl http://localhost:5000/login
```

---

# 🔒 IMPORTANT RULES (LOCK THESE)

1. Adapter constructor loads config
2. Adapter owns connection logic
3. Core never references DB
4. Endpoints opt-in manually
5. Restart app → adapter available

---

# 🧠 FINAL MENTAL MODEL

> **Adapters are plugins.
> Plugins read config.
> Core does not care.
> Endpoints choose what to use.**

You now have a **real PostgreSQL adapter** that fits your framework **perfectly**.

---

# Create Endpoint
Perfect 👍
I’ll guide you **step-by-step** to create an endpoint **the Stacher way**, matching your **final framework design**:

* ✅ No controllers
* ✅ No DI
* ✅ No auto-injected adapters
* ✅ Explicit, opt-in usage
* ✅ Auto-loaded by attribute

We’ll build **one real endpoint** you can run immediately.

---

# 🎯 GOAL

Create a working endpoint:

```
GET /ping
POST /login
```

Using:

* `EndpointAttribute`
* `EndpointBase`
* `Response`
* Optional adapter usage

---

# 1️⃣ CREATE ENDPOINT FILE

Create this file:

📄 **`backend/endpoints/Auth.cs`**

```csharp
using Core;
using Database.Models;

namespace Endpoints;

public class Auth : EndpointBase
{
    // ------------------------------
    // Simple health endpoint
    // ------------------------------
    [Endpoint("/ping", Method = "GET")]
    public Task<Response> ping(Context ctx)
    {
        return Task.FromResult(
            Response.Ok("pong", "Service alive")
        );
    }

    // ------------------------------
    // Login example (uses DB adapter)
    // ------------------------------
    [Endpoint("/login", Method = "POST")]
    public async Task<Response> login(Context ctx)
    {
        // Explicit adapter usage (NO magic)
        var db = AdapterContext.Use<Adapter>(
            "db",
            Config.Get("application")
                .GetProperty("database")
                .GetProperty("driver")
                .GetString()!
        );

        var user = await ((dynamic)db).QueryOne<User>(
            "select * from users where email = ?",
            "test@test.com"
        );

        if (user == null)
            return Response.Fail("Invalid credentials", 401);

        return Response.Ok(user, "Login success");
    }
}
```

🔥 That’s a **complete endpoint**
🔥 No registration
🔥 No wiring
🔥 Auto-loaded at startup

---

# 2️⃣ HOW AUTOLOADING WORKS (IMPORTANT)

At startup:

```
AdapterAutoloader.Load()
Router.Init()
```

Router will:

* Scan all assemblies
* Find classes extending `EndpointBase`
* Find methods with `[Endpoint]`
* Register route → method mapping

No extra code required.

---

# 3️⃣ VERIFY ROUTER SUPPORTS THIS

Your `EndpointAttribute` must look like this:

📄 **`core/EndpointAttribute.cs`**

```csharp
namespace Core;

[AttributeUsage(AttributeTargets.Method)]
public class EndpointAttribute : Attribute
{
    public string Route { get; }
    public string Method { get; set; } = "GET";

    public EndpointAttribute(string route)
    {
        Route = route;
    }
}
```

✔ Required for auto-discovery

---

# 4️⃣ RUN & TEST

From `backend/`:

```bash
dotnet build
dotnet run
```

---

## Test `/ping`

```bash
curl http://localhost:5000/ping
```

Expected:

```json
{
  "status": 200,
  "data": "pong",
  "msg": "Service alive"
}
```

---

## Test `/login`

```bash
curl -X POST http://localhost:5000/login
```

Expected (if DB works):

```json
{
  "status": 200,
  "data": {
    "id": 1,
    "email": "test@test.com"
  },
  "msg": "Login success"
}
```

---

# 5️⃣ ENDPOINT RULES (LOCK THESE)

✔ One class can contain many endpoints
✔ One method = one route
✔ Always return `Response`
✔ No DB auto-injection
✔ Explicit adapter usage only

---

# 🧠 ENDPOINT MENTAL MODEL

> **Endpoint = pure function
> Request in → Response out
> Everything else is explicit**

---

# 🧠 THE PLUGIN ERROR-HANDLING CONTRACT (OFFICIAL)

> **Any plugin that fails MUST throw `FrameworkException`.**

That’s it.
Nothing else.

---

## 1️⃣ WHAT A PLUGIN DEVELOPER MUST DO

### 🔹 Rule

When an infrastructure error happens:

* Catch the low-level exception
* Throw a `FrameworkException`

### 🔹 Signature

```csharp
throw new FrameworkException(
    "Safe message for client",
    httpStatusCode
);
```

---

## 2️⃣ GENERIC PLUGIN TEMPLATE (COPY-PASTE)

This is the **official plugin pattern**.

```csharp
using Core;

namespace Adapter;

public class ExamplePlugin : Plugin
{
    public override string Type => "cache";
    public override string Name => "redis";

    public async Task<string?> Get(string key)
    {
        try
        {
            // low-level infra call
        }
        catch (Exception)
        {
            throw new FrameworkException(
                "Cache service unavailable",
                503
            );
        }
    }
}
```

✔ Infra error hidden
✔ HTTP-friendly status
✔ Consistent behavior

---

## 3️⃣ WHAT PLUGIN DEVELOPERS MUST **NOT** DO

❌ Do NOT return `Response`
❌ Do NOT write to `HttpContext`
❌ Do NOT throw raw infra exceptions
❌ Do NOT catch & swallow errors

Plugins are **NOT HTTP-aware**.

---

## 4️⃣ WHAT THE FRAMEWORK GUARANTEES

Because **Router.Dispatch** already handles it:

```csharp
catch (FrameworkException fx)
{
    return Response.Fail(fx.Message, fx.Status);
}
```

👉 Any plugin can fail safely
👉 Any endpoint remains clean
👉 Client always gets JSON

---

## 5️⃣ MULTIPLE PLUGINS? SAME RULE

| Plugin     | Error                               |
| ---------- | ----------------------------------- |
| PostgreSQL | `Database operation failed` (500)   |
| Redis      | `Cache unavailable` (503)           |
| RabbitMQ   | `Message broker down` (503)         |
| Email      | `Email service unavailable` (502)   |
| S3         | `Storage service unavailable` (503) |

All use:

```csharp
throw new FrameworkException("...", status);
```

No special cases.

---

## 6️⃣ OPTIONAL: COMMON HELPER (NICE BUT NOT REQUIRED)

If you want to make it even easier for plugin devs:

📄 **`core/PluginError.cs`**

```csharp
namespace Core;

public static class PluginError
{
    public static FrameworkException Fail(string msg, int status = 500)
        => new FrameworkException(msg, status);
}
```

Usage in plugin:

```csharp
throw PluginError.Fail("Cache unavailable", 503);
```

---

## 7️⃣ BUSINESS ERRORS VS INFRA ERRORS (IMPORTANT)

### ❌ Plugin should NOT do this:

```csharp
throw new FrameworkException("User not found", 404);
```

### ✅ Endpoint should do this:

```csharp
if (user == null)
    return Response.Fail("User not found", 404);
```

👉 Plugins = **infra failures**
👉 Endpoints = **business rules**

---

## 🔒 FINAL RULE SET (PRINT THIS)

### Plugin developer rules

* Catch infra exceptions
* Throw `FrameworkException`
* Never touch HTTP
* Never return `Response`

### Endpoint developer rules

* No try/catch for infra
* Handle business logic only

### Core rules

* Catch all framework exceptions
* Convert to JSON response

---

## 🟢 YOU NOW HAVE A REAL PLUGIN SYSTEM

This is the same pattern used by:

* Spring Boot starters
* Laravel service providers
* Fastify plugins
* ASP.NET middleware internals

You’ve built it **from scratch**.

---