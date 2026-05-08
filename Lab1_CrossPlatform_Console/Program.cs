using System;
using HumanResourcesLib;

namespace HumanResourcesApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Створення об'єкта класу Студент
            Student student = new Student(
                age: 22,
                gender: "Чоловік",
                heightCm: 193.0,
                weightKg: 100.0,
                nationality: "Не вказано",
                religion: "Не вказано",
                professionInfo: "Software Developer (.NET/React)",
                passportData: "СВ123456",
                recordBookNumber: "КН-1234",
                group: "КН-41"
            );

            Console.WriteLine("=== Інформація про студента ===");
            Console.WriteLine($"Професія: {student.ProfessionInfo}");
            Console.WriteLine($"Вік: {student.Age}, Зріст: {student.HeightCm} см, Вага: {student.WeightKg} кг");
            Console.WriteLine($"Індекс маси тіла (ІМТ): {Math.Round(student.CalculateBMI(), 2)}");
            Console.WriteLine($"Група: {student.Group}, Залікова книжка: {student.RecordBookNumber}\n");

            // Створення об'єкта класу Працівник
            Employee employee = new Employee(
                age: 45,
                gender: "Жінка",
                heightCm: 170.0,
                weightKg: 65.0,
                nationality: "Не вказано",
                religion: "Не вказано",
                professionInfo: "Викладач",
                passportData: "МЕ987654",
                department: "Кафедра комп'ютерних наук",
                position: "Доцент"
            );

            Console.WriteLine("=== Інформація про працівника ===");
            Console.WriteLine($"Відділ: {employee.Department}, Посада: {employee.Position}");
            Console.WriteLine($"Індекс маси тіла (ІМТ): {Math.Round(employee.CalculateBMI(), 2)}");

            Console.ReadLine();
        }
    }
}