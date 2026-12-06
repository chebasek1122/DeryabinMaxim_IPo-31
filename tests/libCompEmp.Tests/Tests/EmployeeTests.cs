namespace libCompEmp.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_WithoutFactory()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var company = new Company("Test", 1);
        context.Companies.Add(company);
        var result = repository.AddEmployee("Ivan", company);

        Assert.Null(result);
    }
    [Fact]
    public void AddEmployeeByCompany()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);
        var company = repository.AddCompany("Company")!;
        var result = repository.AddEmployee("Alex", company);
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal(company.Id, result.CompanyId);
        Assert.Contains(result, company.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyID()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);
        var company = repository.AddCompany("Company")!;
        var result = repository.AddEmployee("Smith", company.Id);
        Assert.NotNull(result);

        Assert.Equal(1, result.Id);
        Assert.Equal(company.Id, result.CompanyId);
    }
    [Fact]
    public void AddMultipleEmployees_AutoIncrementId()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);
        var company = repository.AddCompany("Company")!;

        var emp1 = repository.AddEmployee("Alex", company);
        var emp2 = repository.AddEmployee("Ivan", company);

        Assert.NotNull(emp1);
        Assert.NotNull(emp2);
        Assert.Equal(1, emp1.Id);
        Assert.Equal(2, emp2.Id);
        Assert.Equal(2, company.Employees.Count);
    }

    [Fact]
    public void GetAllEmployeesOfCompany()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);
        var company = repository.AddCompany("Company")!;
        repository.AddEmployee("Alex", company);
        repository.AddEmployee("Stepan", company);
        var result = repository.GetEmployees(company);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public void GetEmployeeByID()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        var company = repository.AddCompany("Test")!;
        var employee = repository.AddEmployee("Alex", company)!;

        var result = repository.GetEmployee(employee.Id, company.Id);

        Assert.NotNull(result);
        Assert.Equal(employee.Id, result.Id);
    }
    [Fact]
    public void GetEmployeeIncorrectID_0AND1()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var result = repository.GetEmployee(0, 1);
        Assert.Null(result);
    }

    [Fact]
    public void GetEmployeeIncorrectID_1AND0()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var result = repository.GetEmployee(1, 0);
        Assert.Null(result);
    }

    [Fact]
    public void GetEmployeeIncorrectID()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var result = repository.GetEmployee(-1, -1);
        Assert.Null(result);
    }
    [Fact]
    public void UpdateEmployee()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);
        var company = repository.AddCompany("Company")!;
        var employee = repository.AddEmployee("Old", company)!;
        employee.Name = "New";
        var result = repository.UpdateEmployee(employee, company);
        Assert.NotNull(result);
        Assert.Equal("New", result.Name);
    }

    [Fact]
    public void RemoveEmployee()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);
        var company = repository.AddCompany("Company")!;
        var employee = repository.AddEmployee("Alex", company)!;
        repository.RemoveEmployee(employee, company);

        Assert.DoesNotContain(employee, company.Employees);
    }
}