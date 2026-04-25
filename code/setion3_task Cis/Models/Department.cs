using System;
using System.Collections.Generic;

namespace setion3_task_Cis.Models;

public partial class Department
{
    public int DepartmentNumber { get; set; }

    public string? DepartmentName { get; set; }

    public string? DepartmentLocation { get; set; }

    public int? ManagerSsn { get; set; }

    public DateOnly? HiringDate { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual Employee? ManagerSsnNavigation { get; set; }

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
}
