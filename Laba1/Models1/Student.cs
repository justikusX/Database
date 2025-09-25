using System;
using System.Collections.Generic;

namespace Database;

public partial class Student
{
    public int CodeStud { get; set; }

    public string Surname { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Lastname { get; set; }

    public DateOnly Birthday { get; set; }

    public decimal Phone { get; set; }

    public int CodeGroup { get; set; }

    public virtual Group CodeGroupNavigation { get; set; } = null!;

    public virtual ICollection<Progress> Progresses { get; set; } = new List<Progress>();
}
