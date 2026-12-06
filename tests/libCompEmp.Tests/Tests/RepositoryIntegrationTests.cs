namespace libCompEmp.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullScenario()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        var company1 = repository.AddCompany("TechCorp")!;
        var company2 = repository.AddCompany("Microsoft")!;

        var emp1 = repository.AddEmployee("Stepan", company1)!;
        var emp2 = repository.AddEmployee("Maris", company1)!;
        var emp3 = repository.AddEmployee("Alex", company2)!;

        Assert.Equal(2, context.Companies.Count);

        Assert.Equal(company1, emp1.Company);

        Assert.Equal(company2, emp3.Company);

        Assert.Equal(2, repository.GetEmployees(company1).Count());

        Assert.Equal(1, repository.GetEmployees(company2).Count());

        Assert.Equal(company1, repository.GetCompany(company1.Id));

        Assert.Equal(emp1, repository.GetEmployee(emp1.Id, company1.Id));
    }
    [Fact]
    public void RemoveCompany_WithEmployees()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        var company = repository.AddCompany("Company")!;
        var emp1 = repository.AddEmployee("Employee1", company)!;
        var emp2 = repository.AddEmployee("Employee2", company)!;

        repository.RemoveCompany(company);

        Assert.Null(repository.GetCompany(company.Id));

        Assert.Null(repository.GetEmployee(emp1.Id, company.Id));

        Assert.Null(emp1.Company);

        Assert.Null(emp2.Company);
        Assert.DoesNotContain(company, context.Companies);
    }
}