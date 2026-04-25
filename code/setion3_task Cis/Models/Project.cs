using System;
using System.Collections.Generic;

namespace setion3_task_Cis.Models;

public partial class Project
{
    public int ProjectNumber { get; set; }

    public string? ProjectName { get; set; }

    public string? ProjectLocation { get; set; }

    public string? City { get; set; }

    public int? DepartmentNumber { get; set; }

    public virtual Department? DepartmentNumberNavigation { get; set; }
}
