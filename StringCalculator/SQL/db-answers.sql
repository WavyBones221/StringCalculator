-- Q1:
CREATE TABLE dbo.Departments (
    DepartmentID INT IDENTITY(1,1) PRIMARY KEY,        -- Department ID
    DepartmentName NVARCHAR(50)                         -- Department Name
);

-- Insert data (explicit identity insert required)
SET IDENTITY_INSERT dbo.Departments ON;

INSERT INTO dbo.Departments (DepartmentID, DepartmentName)
VALUES (1, 'Sales'),
       (2, 'Marketing'),
       (3, 'Engineering'),
       (4, 'Finance'),
       (5, 'Operations');

SET IDENTITY_INSERT dbo.Departments OFF;


-- Q2:
CREATE TABLE dbo.Employees (
    EmployeeID INT IDENTITY(1,1) PRIMARY KEY,          -- Employee ID
    FirstName NVARCHAR(50),                            -- First Name
    LastName NVARCHAR(50),                             -- Last Name
    DepartmentID INT NULL,                             -- Department ID (foreign key)
    
    CONSTRAINT FK_Employees_Departments                -- Foreign key constraint
        FOREIGN KEY (DepartmentID) REFERENCES dbo.Departments(DepartmentID)
);

-- Insert data into Employees table
SET IDENTITY_INSERT dbo.Employees ON;

INSERT INTO dbo.Employees (EmployeeID, FirstName, LastName, DepartmentID)
VALUES (1, 'John', 'Doe', 1),
       (2, 'Jane', 'Smith', 2),
       (3, 'Mark', 'Johnson', 3),
       (4, 'Emily', 'Brown', 2),
       (5, 'Michael', 'Clark', 1),
       (6, 'Susan', 'Lee', 3),
       (7, 'Ted', 'McCall', NULL);

SET IDENTITY_INSERT dbo.Employees OFF;


-- Q3:
CREATE TABLE dbo.Salaries (
    EmployeeID INT NOT NULL,                           -- Employee ID
    Salary DECIMAL(10,2) NOT NULL,                     -- Salary
    EffectiveDate DATE NOT NULL,                       -- Effective Date of Salary
    
    CONSTRAINT PK_Salaries                             -- Primary key constraint
        PRIMARY KEY (EmployeeID, EffectiveDate),

    CONSTRAINT FK_Salaries_Employees                   -- Foreign key constraint
        FOREIGN KEY (EmployeeID) REFERENCES dbo.Employees(EmployeeID)
);

-- Insert salary data
INSERT INTO dbo.Salaries (EmployeeID, Salary, EffectiveDate)
VALUES (1, 40000.00, '2013-01-01'),
       (1, 41000.00, '2015-01-01'),
       (2, 50000.00, '2014-01-02'),
       (3, 35000.00, '2015-01-03'),
       (4, 45000.00, '2018-12-05'),
       (5, 42000.00, '2019-11-06'),
       (6, 38000.00, '2017-07-07');


-- Q4:
CREATE VIEW dbo.vwEmployeeCurrentSalary AS
    SELECT 
        employee.EmployeeID,                        -- Employee ID
        employee.FirstName,                         -- First Name
        employee.LastName,                          -- Last Name
        department.DepartmentName,                  -- Department Name
        ISNULL(salary.Salary, 0) AS CurrentSalary   -- Current Salary (with default as 0)
    FROM dbo.Employees employee
    LEFT JOIN dbo.Departments department ON employee.DepartmentID = department.DepartmentID
    OUTER APPLY (
        SELECT TOP 1 Salary                         -- Latest salary for the employee
        FROM dbo.Salaries salary
        WHERE salary.EmployeeID = employee.EmployeeID
        ORDER BY EffectiveDate DESC
    ) salary;

-- View the results
SELECT * FROM dbo.vwEmployeeCurrentSalary;


-- Q5:
SELECT AVG(CurrentSalary) AS AverageSalary
FROM dbo.vwEmployeeCurrentSalary
WHERE CurrentSalary > 0;


-- Q6:
SELECT TOP 1 *
FROM dbo.vwEmployeeCurrentSalary
ORDER BY CurrentSalary DESC;


-- Q7:
SELECT SUM(CurrentSalary) AS TotalEngineeringSalary
FROM dbo.vwEmployeeCurrentSalary
WHERE DepartmentName = 'Engineering';


-- Q8:
WITH AverageSalary AS (
    SELECT AVG(CurrentSalary) AS AvgSalary
    FROM dbo.vwEmployeeCurrentSalary
    WHERE CurrentSalary > 0
)
SELECT employee.*
FROM dbo.vwEmployeeCurrentSalary employee
CROSS JOIN AverageSalary avgSalary
WHERE employee.CurrentSalary > avgSalary.AvgSalary;


-- Q9:
DECLARE @MarketingDepartmentID INT = (SELECT DepartmentID FROM dbo.Departments WHERE DepartmentName = 'Marketing');

-- Insert new employee into Employees table
INSERT INTO dbo.Employees (FirstName, LastName, DepartmentID)
VALUES ('Mary', 'Johnson', @MarketingDepartmentID);

DECLARE @NewEmployeeID INT = SCOPE_IDENTITY();  -- Get the new employee's ID

-- Insert new salary record for the new employee
INSERT INTO dbo.Salaries (EmployeeID, Salary, EffectiveDate)
VALUES (@NewEmployeeID, 47000.00, GETDATE());


-- Q10:
UPDATE salary
SET salary.Salary = 44000.00
FROM dbo.Salaries salary
JOIN dbo.Employees employee ON salary.EmployeeID = employee.EmployeeID
JOIN dbo.Departments department ON employee.DepartmentID = department.DepartmentID
WHERE department.DepartmentName = 'Sales'
AND salary.EffectiveDate = (
    SELECT MAX(EffectiveDate)
    FROM dbo.Salaries salary2
    WHERE salary2.EmployeeID = employee.EmployeeID
);


-- Q11:
UPDATE salary
SET salary.Salary = salary.Salary * 1.05
FROM dbo.Salaries salary
WHERE salary.EffectiveDate = (
    SELECT MAX(EffectiveDate)
    FROM dbo.Salaries salary2
    WHERE salary2.EmployeeID = salary.EmployeeID
);


-- Q12:
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE; --SERIALIZABLE should prevent dirty reads, non rep reads and phantom rows
                                              --ngl did have to google phantom rows, ive not heard Range‑insert anomalies called that before
BEGIN TRANSACTION;

BEGIN TRY

    -- Update salary for employee with EmployeeID 3
    UPDATE dbo.Salaries
    SET Salary = 47000.00
    WHERE EmployeeID = 3
      AND EffectiveDate = (
            SELECT MAX(EffectiveDate)
            FROM dbo.Salaries
            WHERE EmployeeID = 3
      );

    -- Update department for employee with EmployeeID 3
    UPDATE dbo.Employees
    SET DepartmentID = 1
    WHERE EmployeeID = 3;

    -- Output employee details
    SELECT 
        employee.FirstName,
        employee.LastName,
        department.DepartmentName,
        salary.Salary AS CurrentSalary
    FROM dbo.Employees employee
    JOIN dbo.Departments department ON employee.DepartmentID = department.DepartmentID
    OUTER APPLY (
        SELECT TOP 1 Salary
        FROM dbo.Salaries salary
        WHERE salary.EmployeeID = employee.EmployeeID
        ORDER BY EffectiveDate DESC
    ) salary;

    COMMIT TRANSACTION;

END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    THROW;  -- Re-throw the exception to propagate error to the console, useful if running on ssms job agent since it captures console output and stores it as a log.
END CATCH;