using System;
using System.Collections.Generic;

namespace Database.Models1;

public partial class Progress
{
    public int CodeSubject { get; set; }

    public int CodeLector { get; set; }

    public int CodeStud { get; set; }

    public DateOnly DateExam { get; set; }

    public int Estimate { get; set; }

    public int CodeProgress { get; set; }

    public virtual Lector CodeLectorNavigation { get; set; } = null!;

    public virtual Student CodeStudNavigation { get; set; } = null!;

    public virtual Subject CodeSubjectNavigation { get; set; } = null!;
}
