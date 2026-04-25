using System;
using System.Collections.Generic;

namespace setion3_task_Cis.Models;

public partial class Employee
{
    public int Ssn { get; set; }

    public string? Fname { get; set; }

    public string? Lname { get; set; }

    public string? Gender { get; set; }

    public DateOnly? BirthDate { get; set; }

    public int? DepartmentNumber { get; set; }

    public virtual Department? DepartmentNumberNavigation { get; set; }

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    public virtual ICollection<Dependent> Dependents { get; set; } = new List<Dependent>();
}
