using System;
using System.Collections.Generic;

namespace setion3_task_Cis.Models;

public partial class WorksOn
{
    public int? Hours { get; set; }

    public int? Ssn { get; set; }

    public int? ProjectNumber { get; set; }

    public virtual Project? ProjectNumberNavigation { get; set; }

    public virtual Employee? SsnNavigation { get; set; }
}
