CREATE TABLE Department(
	DepartmentId INT PRIMARY KEY IDENTITY(1,1),
	DepartmentName NVARCHAR(100) NOT NULL
)

CREATE TABLE Employee(
	EmployeeId INT PRIMARY KEY IDENTITY(1,1),
	EmployeeName NVARCHAR(100) NOT NULL,
	DepartmentId INT,
	FOREIGN KEY (DepartmentId) REFERENCES Department(DepartmentId) 
)