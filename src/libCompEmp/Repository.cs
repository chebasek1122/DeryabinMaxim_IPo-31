namespace libCompEmp;

public class Repository : IRepository, IDisposable
{
    private CEFactory? _factory;
    private readonly ApplicationContext _context;
    private bool _disposed;

    public Repository(ApplicationContext context)
    {
        _context = context;
    }

    public ApplicationContext Context => _context;

    public void FactoryRegistration(CEFactory factory)
    {
        _factory = factory;
    }

    public Company? AddCompany(string companyName)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(Repository));
        if (_factory == null)
            return null;
        return _factory.CreateCompany(companyName);
    }

    public int AddCompanies(List<Company> companieslist)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(Repository));
        if (companieslist == null)
            throw new ArgumentNullException(nameof(companieslist));
        _context.Companies.Clear();
        if (companieslist.Count == 0)
            return 0;
        foreach (var company in companieslist)
        {
            _context.Companies.Add(company);
        }
        return companieslist.Count;
    }

    public Company? UpdateCompany(Company company)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(Repository));
        if (company is null)
            throw new ArgumentNullException(nameof(company));
        if (string.IsNullOrWhiteSpace(company.Name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(company));
        var found = _context.Companies.FirstOrDefault(c => c.Id == company.Id);
        if (found == null)
            return null;
        found.Name = company.Name;
        return found;
    }

    public void RemoveCompany(Company company)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(Repository));

        if (company == null)
            return;
        foreach (var employee in company.Employees)
        {
            employee.Company = null;
        }
        company.Employees.Clear();
        _context.Companies.Remove(company);
    }

    public IEnumerable<Company> GetCompanies()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(Repository));
        return _context.Companies.ToList();
    }

    public Company? GetCompany(int id)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(Repository));
        if (id <= 0)
            return null;
        return _context.Companies.FirstOrDefault(c => c.Id == id);
    }
    public Employee? AddEmployee(string employeeName, Company company)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(Repository));
        if (_factory == null)
            return null;
        return _factory.CreateEmployee(employeeName, company);
    }

    public Employee? AddEmployee(string employeeName, int companyId)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(Repository));
        if (_factory == null)
            return null;
        return _factory.CreateEmployee(employeeName, companyId);
    }

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(Repository));
        if (company == null)
            throw new ArgumentNullException(nameof(company));
        if (emplist == null)
            throw new ArgumentNullException(nameof(emplist));
        company.Employees.Clear();
        if (emplist.Count == 0)
            return 0;
        foreach (var emp in emplist)
        {
            company.Employees.Add(emp);
        }
        return emplist.Count;
    }
    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(Repository));
        if (employee == null)
            throw new ArgumentNullException(nameof(employee));
        var existingEmployee = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existingEmployee == null)
            return null;
        existingEmployee.Name = employee.Name;
        return existingEmployee;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(Repository));
        if (employee == null || company == null)
            return;
        var found = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (found == null)
            return;
        company.Employees.Remove(found);
    }
    public IEnumerable<Employee> GetEmployees(Company company)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(Repository));
        if (company == null)
            return new List<Employee>();
        return company.Employees;
    }
    public Employee? GetEmployee(int employeeId, int companyId)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(Repository));

        if (employeeId <= 0 || companyId <= 0)
            return null;
        var comp = GetCompany(companyId);
        if (comp == null)
            return null;

        return comp.Employees.FirstOrDefault(e => e.Id == employeeId);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}