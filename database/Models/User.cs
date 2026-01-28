namespace Database.Models;

public class User
{
    public int id { get; set; }
    public string email { get; set; } = "";
    public string password { get; set; } = "";
    public DateTime created_at { get; set; }
}
