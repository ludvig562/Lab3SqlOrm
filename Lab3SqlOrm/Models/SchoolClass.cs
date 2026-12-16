using System;
using System.Collections.Generic;

namespace Lab3SqlOrm.Models;

public partial class SchoolClass
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int TeacherId { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    public virtual Staff Teacher { get; set; } = null!;
}
