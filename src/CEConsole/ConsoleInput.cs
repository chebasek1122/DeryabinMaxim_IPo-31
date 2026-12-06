namespace CEConsole;

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        int result;
        Console.Write(prompt);
        while (!int.TryParse(Console.ReadLine(), out result))
        {
            ViewUtils.PrintError("Введите целое число.");
            Console.Write(prompt);
        }
        return result;
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? null : input.Trim();
    }

    public static bool Confirm(string prompt = "Подтвердите действие (y/n): ")
    {
        Console.Write(prompt);
        while (true)
        {
            var input = Console.ReadLine()?.Trim().ToLower();
            if (input == "y" || input == "yes" || input == "да" || input == "д") return true;
            if (input == "n" || input == "no" || input == "нет" || input == "н") return false;
            ViewUtils.PrintError("Введите y/n, yes/no , либо да/нет.");
            Console.Write(prompt);
        }
    }
}