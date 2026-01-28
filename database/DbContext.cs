using Core;
using Database.Models;

namespace Database;

public class DbContext
{
    private readonly dynamic db;

    public DbContext()
    {
        // Resolve DB plugin dynamically
        db = PluginContext.Use("db", "pgsql");
    }

    // ============================
    // USER QUERIES
    // ============================

    public Task<List<User>> Users()
    {
        return db.QueryMany<User>(
            "select * from users order by id"
        );
    }

    public Task<User?> FindUserById(int id)
    {
        return db.QueryOne<User>(
            "select * from users where id = ?",
            id
        );
    }

    public Task<User?> FindUserByEmail(string email)
    {
        return db.QueryOne<User>(
            "select * from users where email = ?",
            email
        );
    }

    // ============================
    // USER COMMANDS (WRITE)
    // ============================

    public Task InsertUser(string email, string password)
    {
        return db.QueryOne<object>(
            "insert into users(email, password) values (?, ?)",
            email,
            password
        );
    }
}
