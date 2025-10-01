using System;

class Employee
{
    public string Name;
    public int Age;
    public string Position;
    public double Salary;

    // Конструктор по умолчанию
    public Employee()
    {
        Name = "Неизвестно";
        Age = 0;
        Position = "Не указана";
        Salary = 0;
    }

    // Конструктор с параметрами
    public Employee(string name, int age, string position, double salary)
    {
        Name = name;
        Age = age;
        Position = position;
        Salary = salary;
    }

    // Методы для установки значений
    public void SetName(string name) => Name = name;
    public void SetAge(int age) => Age = age;
    public void SetPosition(string position) => Position = position;
    public void SetSalary(double salary) => Salary = salary;

    // Методы для получения значений
    public string GetName() => Name;
    public int GetAge() => Age;
    public string GetPosition() => Position;
    public double GetSalary() => Salary;

    // Расчет годового дохода
    public double GetYearlyIncome()
    {
        return Salary * 12;
    }

    // Вывод информации
    public void PrintInfo()
    {
        Console.WriteLine($"Имя: {Name}");
        Console.WriteLine($"Возраст: {Age}");
        Console.WriteLine($"Должность: {Position}");
        Console.WriteLine($"Зарплата: {Salary} руб/мес");
        Console.WriteLine($"Годовой доход: {GetYearlyIncome()} руб");
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        // Создаем сотрудников
        Employee emp1 = new Employee("Иван Петров", 30, "Менеджер", 5000);
        Employee emp2 = new Employee("Мария Сидорова", 25, "Бухгалтер", 4500);
        Employee emp3 = new Employee();

        // Тестируем
        emp1.PrintInfo();
        emp2.PrintInfo();

        // Изменяем данные третьего сотрудника
        emp3.SetName("Алексей Козлов");
        emp3.SetAge(28);
        emp3.SetPosition("Программист");
        emp3.SetSalary(6000);
        emp3.PrintInfo();
    }
}