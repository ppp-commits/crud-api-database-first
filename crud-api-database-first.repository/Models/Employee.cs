using System;
using System.Collections.Generic;

namespace crud_api_database_first.repository.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Department { get; set; }
}
