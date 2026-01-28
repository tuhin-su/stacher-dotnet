using System;
using System.Collections.Generic;

namespace project.database.Models;

public partial class Users
{
    public int Id { get; set; }

    public DateOnly? CreateTime { get; set; }

    public string? Name { get; set; }
}
