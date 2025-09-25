using System;
using System.Collections.Generic;

namespace Database;

public partial class Subject
{
    public int CodeSubject { get; set; }

    public string NameSubject { get; set; } = null!;

    public int CountHours { get; set; }

    public virtual ICollection<Progress> Progresses { get; set; } = new List<Progress>();
}
