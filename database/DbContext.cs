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

    public Task<List<Users>> Users()
    {
        return db.QueryMany<Users>(
            "select * from users order by id"
        );
    }

    public Task<Users?> FindUserById(int id)
    {
        return db.QueryOne<Users>(
            "select * from users where id = ?",
            id
        );
    }

    public Task<Users?> FindUserByEmail(string email)
    {
        return db.QueryOne<Users>(
            "select * from users where email = ?",
            email
        );
    }

    // ============================
    // USER COMMANDS (WRITE)
    // ============================

    public Task InsertUser(string name)
    {
        return db.QueryOne<object>(
            "insert into users(name) values ( ?) returning id",
            name
        );
    }
}
