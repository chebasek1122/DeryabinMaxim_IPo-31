using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repository;

    public Menu()
    {
        _repository = AppContextInitializer.CreateRepository();
    }

    public void Run()
    {
        bool running = true;
        while (running)
        {
            ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");
            Console.WriteLine();

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    CompanyMenu();
                    break;
                case 2:
                    EmployeeMenu();
                    break;
                case 3:
                    ViewData();
                    break;
                case 4:
                    ClearData();
                    break;
                case 5:
                    running = false;
                    break;
                default:
                    ViewUtils.PrintError("Неверный выбор.");
                    break;
            }
        }
    }

    private void CompanyMenu()
    {
        bool inMenu = true;
        while (inMenu)
        {
            ViewUtils.PrintHeader("Управление компаниями");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");
            Console.WriteLine();

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1: AddCompany(); break;
                case 2: ShowCompanies(); break;
                case 3: UpdateCompany(); break;
                case 4: RemoveCompany(); break;
                case 5: inMenu = false; break;
                default: ViewUtils.PrintError("Неверный выбор."); break;
            }
        }
    }

    private void AddCompany()
    {
        ViewUtils.PrintHeader("Добавление компании");
        var name = ConsoleInput.ReadString("Введите название компании: ");
        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Название не может быть пустым.");
            Console.ReadKey();
            return;
        }

        var company = _repository.AddCompany(name);
        if (company != null)
        {
            ViewUtils.PrintMessage($"Компания '{company.Name}' успешно добавлена с ID {company.Id}.");
        }
        else
        {
            ViewUtils.PrintError("Не удалось создать компанию.");
        }
        Console.ReadKey();
    }

    private void ShowCompanies()
    {
        ViewUtils.PrintHeader("Список компаний");
        var companies = _repository.GetCompanies();
        if (!companies.Any())
        {
            Console.WriteLine("Список компаний пуст.");
        }
        else
        {
            foreach (var c in companies)
            {
                ViewUtils.PrintCompanyInfo(c);
            }
        }
        Console.ReadKey();
    }

    private void UpdateCompany()
    {
        ViewUtils.PrintHeader("Обновление компании");
        int id = ConsoleInput.ReadInt("Введите ID компании для обновления: ");
        var company = _repository.GetCompany(id);
        if (company == null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Console.ReadKey();
            return;
        }

        var newName = ConsoleInput.ReadString($"Введите новое название (текущее: {company.Name}): ");
        if (string.IsNullOrWhiteSpace(newName))
        {
            ViewUtils.PrintError("Название не может быть пустым.");
            Console.ReadKey();
            return;
        }

        company.Name = newName;
        var updated = _repository.UpdateCompany(company);
        if (updated != null)
        {
            ViewUtils.PrintMessage("Компания успешно обновлена.");
        }
        else
        {
            ViewUtils.PrintError("Ошибка обновления.");
        }
        Console.ReadKey();
    }

    private void RemoveCompany()
    {
        ViewUtils.PrintHeader("Удаление компании");
        int id = ConsoleInput.ReadInt("Введите ID компании для удаления: ");
        var company = _repository.GetCompany(id);
        if (company == null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Console.ReadKey();
            return;
        }
        Console.WriteLine($"Вы собираетесь удалить компанию '{company.Name}' и всех её сотрудников.");
        if (ConsoleInput.Confirm("Подтвердите удаление (y/n): "))
        {
            _repository.RemoveCompany(company);
            ViewUtils.PrintMessage("Компания и связанные сотрудники удалены.");
        }
        else
        {
            ViewUtils.PrintMessage("Действие отменено.");
        }
        Console.ReadKey();
    }

    private void EmployeeMenu()
    {
        bool inMenu = true;
        while (inMenu)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать сотрудников");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");
            Console.WriteLine();

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1: AddEmployee(); break;
                case 2: ShowEmployees(); break;
                case 3: UpdateEmployee(); break;
                case 4: RemoveEmployee(); break;
                case 5: inMenu = false; break;
                default: ViewUtils.PrintError("Неверный выбор. "); break;
            }
        }
    }

    private void AddEmployee()
    {
        ViewUtils.PrintHeader("Добавление сотрудника");
        int companyId = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repository.GetCompany(companyId);
        if (company == null)
        {
            ViewUtils.PrintError("Компания с таким ID не найдена.");
            Console.ReadKey();
            return;
        }

        var name = ConsoleInput.ReadString("Введите имя сотрудника: ");
        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Имя не может быть пустым. ");
            Console.ReadKey();
            return;
        }

        var employee = _repository.AddEmployee(name, company);
        if (employee != null)
        {
            ViewUtils.PrintMessage($"Сотрудник '{employee.Name}' добавлен в компанию '{company.Name}' с Id {employee.Id}.");
        }
        else
        {
            ViewUtils.PrintError("Не удалось создать сотрудника.");
        }
        Console.ReadKey();
    }

    private void ShowEmployees()
    {
        ViewUtils.PrintHeader("Список сотрудников");
        int companyId = ConsoleInput.ReadInt("Введите ID компании для просмотра сотрудников (0 - все): ");

        if (companyId == 0)
        {
            foreach (var c in _repository.GetCompanies())
            {
                ViewUtils.PrintCompanyInfo(c);
                foreach (var e in c.Employees)
                {
                    ViewUtils.PrintEmployeeInfo(e);
                }
            }
        }
        else
        {
            var company = _repository.GetCompany(companyId);
            if (company == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
            }
            else
            {
                ViewUtils.PrintCompanyInfo(company);
                foreach (var e in company.Employees)
                {
                    ViewUtils.PrintEmployeeInfo(e);
                }
            }
        }
        Console.ReadKey();
    }

    private void UpdateEmployee()
    {
        ViewUtils.PrintHeader("Обновление сотрудника");
        int companyId = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repository.GetCompany(companyId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Console.ReadKey();
            return;
        }

        int empId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
        var employee = _repository.GetEmployee(empId, companyId);
        if (employee == null)
        {
            ViewUtils.PrintError("Сотрудник не найден в этой компании.");
            Console.ReadKey();
            return;
        }

        var newName = ConsoleInput.ReadString($"Введите новое имя (текущее: {employee.Name}): ");
        if (string.IsNullOrWhiteSpace(newName))
        {
            ViewUtils.PrintError("Имя не может быть пустым.");
            Console.ReadKey();
            return;
        }

        employee.Name = newName;
        var updated = _repository.UpdateEmployee(employee, company);
        if (updated != null)
        {
            ViewUtils.PrintMessage("Сотрудник успешно обновлен.");
        }
        else
        {
            ViewUtils.PrintError("Ошибка обновления.");
        }
        Console.ReadKey();
    }

    private void RemoveEmployee()
    {
        ViewUtils.PrintHeader("Удаление сотрудника");
        int companyId = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repository.GetCompany(companyId);
        if (company == null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Console.ReadKey();
            return;
        }

        int empId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
        var employee = _repository.GetEmployee(empId, companyId);
        if (employee == null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine($"Вы собираетесь удалить сотрудника '{employee.Name}'.");
        if (ConsoleInput.Confirm("Подтвердите удаление (y/n): "))
        {
            _repository.RemoveEmployee(employee, company);
            ViewUtils.PrintMessage("Сотрудник удален. ");
        }
        else
        {
            ViewUtils.PrintMessage("Действие отменено. ");
        }
        Console.ReadKey();
    }
    private void ViewData()
    {
        ViewUtils.PrintHeader("Просмотр данных");
        var companies = _repository.GetCompanies().ToList();
        Console.WriteLine($"Всего компаний: {companies.Count}");
        Console.WriteLine();

        foreach (var company in companies)
        {
            ViewUtils.PrintCompanyInfo(company);
            foreach (var employee in company.Employees)
            {
                ViewUtils.PrintEmployeeInfo(employee);
            }
            ViewUtils.PrintSeparator();
        }
        Console.ReadKey();
    }
    private void ClearData()
    {
        ViewUtils.PrintHeader("Очистка всех данных");
        if (ConsoleInput.Confirm("Вы уверены, что хотите удалить все данные? (y/n): "))
        {
            _repository.Context.Companies.Clear();
            ViewUtils.PrintMessage("Все данные успешно очищены.");
        }
        else
        {
            ViewUtils.PrintMessage("Очистка отменена.");
        }
        Console.ReadKey();
    }
}