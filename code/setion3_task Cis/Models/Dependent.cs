using System;
using System.Collections.Generic;

namespace setion3_task_Cis.Models;

public partial class Dependent
{
    public string DependentName { get; set; } = null!;

    public string? Gender { get; set; }

    public DateOnly? BirthDate { get; set; }

    public int? Ssn { get; set; }

    public virtual Employee? SsnNavigation { get; set; }
}
