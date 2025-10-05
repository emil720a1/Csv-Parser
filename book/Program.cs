using System.Collections.Generic;
using System.Linq;
public class EmployeeParsedData
{
    private string name;
    private string email;
    private DateTime startingDate;
    private string role;

    public string GetName() => name;
    public void SetName(string name) => this.name = name;

    public string GetEmail() => email;
    public void SetEmail(string email) => this.email = email;

    public DateTime GetStartingDate() => startingDate;
    public void SetStartingDate(DateTime startingDate) => this.startingDate = startingDate;

    public string GetRole() => role;
    public void SetRole(string role) => this.role = role;
}

public class Employee
{
    private string name;
    private string email;
    private DateTime startingDate;
    private string role;

    public Employee(string name, string email, DateTime startingDate, string role)
    {
        this.name = name;
        this.email = email;
        this.startingDate = startingDate;
        this.role = role;
    }

    public string GetName() => name;
    public void SetName(string name) => this.name = name;

    public string GetEmail() => email;
    public void SetEmail(string email) => this.email = email;

    public DateTime GetStartingDate() => startingDate;
    public void SetStartingDate(DateTime startingDate) => this.startingDate = startingDate;

    public string GetRole() => role;
    public void SetRole(string role) => this.role = role;
}


public class ImportResult
{
    private List<Employee> addedEmployees = new List<Employee>();
    private List<Employee> updatedEmployees = new List<Employee>();

    public void AddedNewEmployee(Employee employee)
    {
        addedEmployees.Add(employee);
    }

    public void UpdateEmployee(Employee employee)
    {
        updatedEmployees.Add(employee);
    }

    public List<Employee> GetAddedEmployees() => new List<Employee>(addedEmployees);
    public List<Employee> GetUpdatedEmployees() => new List<Employee>(updatedEmployees);
}


public class EmployeeRepository
{
    private List<Employee> employees = new List<Employee>();

    public Employee FindByEmail(string email)
    {
        return employees.FirstOrDefault(e => e.GetEmail() == email);
    }

    public void Save(Employee employee)
    {
        employees.Add(employee);
    }

    public void Update(Employee employee)
    {
        var existing = FindByEmail(employee.GetEmail());
        if (existing != null)
        {
            existing.SetName(employee.GetName());
            existing.SetStartingDate(employee.GetStartingDate());
            existing.SetRole(employee.GetRole());
        }
    }
}


public class CsvParserLibrary
{
    public enum Mode
    {
        IGNORE_ERRORS,
        STRICT_MODE
    }

    private Mode currentMode;
    private Type objectType;

    public void SetMode(Mode mode)
    {
        currentMode = mode;
    }

    public void SetObjectType(Type type)
    {
        objectType = type;
    }

    public List<EmployeeParsedData> Parse(string csv)
    {
        var result = new List<EmployeeParsedData>();
        var lines = csv.Split('\n');
        
        foreach (var line in lines)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                var data = line.Split(',');
                if (data.Length >= 4)
                {
                    var employee = new EmployeeParsedData();
                    employee.SetName(data[0].Trim());
                    employee.SetEmail(data[1].Trim());
                    employee.SetStartingDate(DateTime.Parse(data[2].Trim()));
                    employee.SetRole(data[3].Trim());
                    
                    result.Add(employee);
                }
            }
        }
        
        return result;
    }
}
public class EmployeeImportCSVParser
{
    public List<EmployeeParsedData> Parse(string csv)
    {
        var csvParser = new CsvParserLibrary();
        csvParser.SetMode(CsvParserLibrary.Mode.IGNORE_ERRORS);
        csvParser.SetObjectType(typeof(EmployeeParsedData));
        return csvParser.Parse(csv);
    }
}


class ImportEmployeeService
{
    private EmployeeRepository employees;
    private EmployeeImportCSVParser parser;

    public ImportEmployeeService(EmployeeRepository employees, EmployeeImportCSVParser parser)
    {
        this.employees = employees;
        this.parser = parser;
    }

    public ImportResult Import(string csv)
    {
        var result = new ImportResult();
        var importedEmployees = parser.Parse(csv);

        foreach (var importedEmployee in importedEmployees)
        {
            var existingEmployee = employees.FindByEmail(importedEmployee.GetEmail());

            if (existingEmployee == null)
            {
                CreateNewEmployee(importedEmployee, result);
            }
            else
            {
                UpdateEmployee(importedEmployee, existingEmployee, result);
            }
        }
        return result;
    }
    private void CreateNewEmployee(EmployeeParsedData importedEmployee, ImportResult result)
    {
            var newEmployee = new Employee(
                 importedEmployee.GetName(),
                 importedEmployee.GetEmail(),
                 importedEmployee.GetStartingDate(),
                 importedEmployee.GetRole()
                );
            employees.Save(newEmployee);
            result.AddedNewEmployee(newEmployee);
            
    }

    private void UpdateEmployee(EmployeeParsedData importedEmployee, Employee currentEmployee, ImportResult result)
    {
        currentEmployee.SetName(importedEmployee.GetName());
        currentEmployee.SetStartingDate(importedEmployee.GetStartingDate());
        currentEmployee.SetRole(importedEmployee.GetRole());
        employees.Update(currentEmployee);
        result.UpdateEmployee(currentEmployee);
    }
 }