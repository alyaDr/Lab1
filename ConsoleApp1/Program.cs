using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1_Car
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. создаем объект класса Car
            Car car = new Car();

            // 2. создаем объект класса Car (повторно для соответствия заданию)
            Car car2 = new Car(); // Можно использовать car, но по заданию - создаем два объекта

            // 3. задаем значения полям объекта
            car.Brand = "Жигули";
            car.Number = "Т144ТО";
            car.Mileage = 10350;

            // 4. выводим данные объекта
            car.Show();

            // 5. рассчитываем и выводим среднегодовой пробег для возраста 2 года
            int age = 2;
            Console.WriteLine($"Среднегодовой пробег за {age} года: {car.AverageYearlyMileage(age)} км");

            Console.ReadKey();
        }
    }
    class Car
    {
        // открытые поля
        public string Brand; // марка автомобиля
        public string Number; // государственный номер
        public int Mileage; // пробег в километрах

        // метод для отображения данных
        public void Show()
        {
            Console.WriteLine($"Автомобиль: Марка = {Brand}, Номер = {Number}, Пробег = {Mileage} км");
        }

        // метод расчета среднего пробега для заданного возраста
        public double AverageYearlyMileage(int ageInYears)
        {
            if (ageInYears <= 0)
            {
                return 0; // защита от деления на ноль
            }

            // среднегодовой пробег = общий пробег / возраст в годах
            return (double)Mileage / ageInYears;
        }
    }
}
