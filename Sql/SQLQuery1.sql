use [company(cis)]

create table Departments(
Department_Number int primary key,
Department_Name nvarchar(50),
Department_Location nvarchar(50),
ManagerSSN int,
Hiring_Date Date ,
)

create table employees(
SSN int primary key ,
Fname nvarchar(50),
Lname nvarchar(50),
Gender nvarchar(20),
BirthDate Date,
Department_Number int ,
constraint FK_employee_department foreign key (Department_Number) references Departments(Department_Number), 

)

create table Project(
Project_Number int primary key,
Project_Name nvarchar(50),
Project_Location nvarchar(50),
City nvarchar,
Department_Number int,
foreign key (Department_Number) references Departments(Department_Number)

)

create table Dependents(
Dependent_Name varchar primary key ,
Gender nvarchar(20),
BirthDate Date,
SSN int ,
foreign key (SSN) references employees(SSN)
)


create table Works_on(
Hours int ,
SSN int,
Project_Number int,
foreign key (SSN) references employees(SSN), 
foreign key (Project_Number) references Project(Project_Number)
)
