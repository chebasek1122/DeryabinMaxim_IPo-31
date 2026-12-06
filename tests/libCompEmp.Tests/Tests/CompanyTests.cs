namespace libCompEmp.Tests;

public class CompanyTests
{
    [Fact]
    public void AddCompany_WithoutFactory()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);

        var result = repository.AddCompany("Company");

        Assert.Null(result);
        Assert.Empty(context.Companies);
    }

    [Fact]
    public void AddCompany_WithFactory()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        var result = repository.AddCompany("Company");

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Company", result.Name);
        Assert.Contains(result, context.Companies);
    }

    [Fact]
    public void AddMultipleCompanies_AutoIncrementId()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        var comp1 = repository.AddCompany("Company1");
        var comp2 = repository.AddCompany("Company2");
        var comp3 = repository.AddCompany("Company3");

        Assert.NotNull(comp1);
        Assert.NotNull(comp2);
        Assert.NotNull(comp3);
        Assert.Equal(1, comp1.Id);
        Assert.Equal(2, comp2.Id);
        Assert.Equal(3, comp3.Id);
        Assert.Equal(3, context.Companies.Count);
    }

    [Fact]
    public void GetAllCompanies()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);
        repository.AddCompany("Company1");
        repository.AddCompany("Company2");
        var result = repository.GetCompanies();

        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public void ObtainingCompany_ByID()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);
        var created = repository.AddCompany("Company")!;
        var result = repository.GetCompany(created.Id);
        Assert.NotNull(result);
        Assert.Equal(created.Id, result.Id);
        Assert.Equal("Company", result.Name);
    }

    [Fact]
    public void GetCompanyWithIncorrectId_0()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var result = repository.GetCompany(0);
        Assert.Null(result);
    }

    [Fact]
    public void GetCompanyWithIncorrectId()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var result = repository.GetCompany(-1);
        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompany()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);
        var company = repository.AddCompany("Old Name")!;
        company.Name = "New Name";
        var result = repository.UpdateCompany(company);
        Assert.NotNull(result);
        Assert.Equal("New Name", result.Name);
    }

    [Fact]
    public void RemoveCompany()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);
        var company = repository.AddCompany("Test")!;
        var employee = repository.AddEmployee("Alex", company)!;
        repository.RemoveCompany(company);
        Assert.DoesNotContain(company, context.Companies);
        Assert.Null(repository.GetCompany(company.Id));
        Assert.Null(employee.Company);
    }
}