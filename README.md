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
