# 🚀 Stacher Framework

**A high-performance, annotation-driven API framework for modern backend development**

Stacher is a **minimal, fast, and opinionated backend framework** designed for developers who want **full control**, **predictable performance**, and **clean architecture**—without the overhead of traditional MVC frameworks.

---

## ✨ Why Stacher?

Stacher was built to solve common problems in modern backend development:

* Heavy frameworks with complex lifecycles
* Slow startup times
* Too much “magic”
* Manual endpoint registration
* Inconsistent API responses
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
8. **Easy to reason about**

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

### What this means:

* No controllers
* No middleware chains
* No attribute routing per request
* No session state
* No hidden behavior

---

## 📁 Project Structure

```
project/
├── core/        # Framework internals (rarely changed)
├── endpoints/   # Developer-defined APIs
├── database/    # Models, DTOs, migrations
├── adapter/     # DB, MQ, Cache adapters
├── utility/     # Helpers (JWT, Hash, Validation)
├── config/      # Application configuration
```

### Responsibility Split

* **core** → framework authors
* **endpoints** → application developers
* **adapter** → infrastructure engineers

---

## 🔌 Endpoint System (`@endpoint` style)

Stacher uses annotation-style endpoint definitions.

### Example

```csharp
public class Auth : EndpointBase
{
    [Endpoint("/login", Method = "POST")]
    public async Task<Response> login(Context ctx)
    {
        return Response.Ok(null, "Login successful");
    }
}
```

### Key Benefits

* Multiple endpoints per class
* Explicit public API contract
* No controller classes
* No manual registration
* Auto-discovered at startup

---

## 📦 Unified Response Contract (Mandatory)

Every endpoint **must** return a `Response` object.

### Response Format

```json
{
  "status": 200,
  "data": null,
  "msg": "Success"
}
```

### Why this matters

* Consistent client handling
* Simple logging and tracing
* Easy monitoring and debugging
* Stable API contracts
* Easier versioning

---

## 🗄️ Database Access

All endpoints automatically receive a database adapter:

```csharp
protected readonly dynamic db;
```

### Example

```csharp
var user = await db.QueryOne<User>(
    "select * from users where email=?",
    email
);
```

### Rules

* Endpoints do **not** know which database is used
* Database implementation is swappable
* SQL or ORM can be used
* Models live in `database/Models`

---

## 🔁 Adapter System (Infrastructure Isolation)

Adapters isolate infrastructure concerns from business logic.

### Supported Adapter Types

* Database
* Message Queue
* Cache
* External services

### Why adapters exist

* Avoid vendor lock-in
* Improve testability
* Enable future replacements
* Keep endpoints clean

---

## ⚙️ Configuration

All configuration lives in `config/`.

```
config/
├── application.json
├── database.json
└── cache.json
```

Rules:

* No hard-coded secrets
* Loaded once at startup
* Consumed by adapters and core

---

## ⚡ Performance Model

### What Stacher Does

* Reflection only once (startup)
* Delegate caching
* Async I/O
* No middleware chains
* No dependency injection container

### What Stacher Avoids

* Runtime scanning
* Attribute routing per request
* Heavy abstractions
* Global mutable state

**Result:** predictable, low-latency execution.

---

## 🔐 Security Principles

* Routes are immutable after startup
* No exposure of class names
* Centralized request handling
* Centralized authentication (future)
* Smaller attack surface

Security is enforced in **core**, not scattered across endpoints.

---

## 👩‍💻 Developer Guidelines

### Do

* Write small, focused endpoints
* Always return `Response`
* Use adapters for external systems
* Keep business logic inside endpoints
* Add shared logic to `utility`

### Don’t

* Modify core routing logic
* Return raw objects
* Access infrastructure directly
* Add runtime magic
* Introduce global state

---

## ✅ When to Use Stacher

* Microservices
* Internal APIs
* SaaS backends
* High-throughput systems
* API gateways
* Startup projects
* College projects that need a production path

---

## ❌ When Not to Use Stacher

* Full MVC web applications
* Server-side rendered UIs
* UI-heavy frameworks
* Applications needing runtime plugin injection

---

## 🛣️ Roadmap

Planned without breaking core principles:

* Source Generators (remove reflection)
* OpenAPI generation
* Authentication & RBAC
* Rate limiting
* Plugin system
* Gateway mode