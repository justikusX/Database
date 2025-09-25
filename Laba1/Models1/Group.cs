using System;
using System.Collections.Generic;

namespace Database;

public partial class Group
{
    public int CodeGroup { get; set; }

    public string? NameGroup { get; set; }

    public int NumCourse { get; set; }

    public string? NameSpeciality { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
