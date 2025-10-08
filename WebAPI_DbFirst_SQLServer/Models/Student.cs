using System;
using System.Collections.Generic;

namespace WebAPI_DbFirst_SQLServer.Models;

public partial class Student
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? Age { get; set; }
}
