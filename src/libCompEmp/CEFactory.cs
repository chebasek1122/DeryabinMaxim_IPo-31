namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed;

    public CEFactory(Repository repository)
    {
        _repo = repository;
    }

    public Company CreateCompany(string companyName)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(CEFactory));
        int NewId;
        if (_repo.Context.Companies.Count == 0)
            NewId = 1;
        else
            NewId = _repo.Context.Companies.Max(c => c.Id) + 1;
        Company company = new Company(companyName, NewId);
        _repo.Context.Companies.Add(company);
        return company;
    }

    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(CEFactory));
        Company? foundCompany = _repo.Context.Companies.FirstOrDefault(c => c.Id == companyId);
        if (foundCompany == null)
            return null;
        int NewEmployeeId;
        if (foundCompany.Employees.Count == 0)
            NewEmployeeId = 1;
        else
            NewEmployeeId = foundCompany.Employees.Max(e => e.Id) + 1;
        Employee employee = new Employee(employeeName, NewEmployeeId, companyId);
        foundCompany.Employees.Add(employee);
        return employee;
    }
    public Employee? CreateEmployee(string employeeName, Company company)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(CEFactory));
        if (company == null)
            return null;
        int NewEmployeeId;
        if (company.Employees.Count == 0)
            NewEmployeeId = 1;
        else
            NewEmployeeId = company.Employees.Max(e => e.Id) + 1;
        Employee employee = new Employee(employeeName, NewEmployeeId, company);
        company.Employees.Add(employee);
        return employee;
    }
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}