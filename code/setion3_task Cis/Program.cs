using setion3_task_Cis.Models;

using var context = new CompanyCisContext();


var newDept = new Department { DepartmentNumber = 10, DepartmentName = "IT" };
context.Departments.Add(newDept);


var newEmp = new Employee
{
    Ssn = 2,
    Fname = "Ahmed",
    Lname = "Ali",
    DepartmentNumber = 10 
};
context.Add(newEmp);


context.SaveChanges();

Console.WriteLine("employee added successully");