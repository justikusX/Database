using System;
using System.Collections.Generic;

namespace Database;

public partial class Lector
{
    public DateOnly Date { get; set; }

    public string Post { get; set; } = null!;

    public string Science { get; set; } = null!;

    public string? NameLector { get; set; }

    public int CodeLector { get; set; }

    public virtual ICollection<Progress> Progresses { get; set; } = new List<Progress>();
}
