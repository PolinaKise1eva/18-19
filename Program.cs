using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace MyProgram
{
    class Program
    {
        static void Main()
        {
            string inputFilePath = "/home/polina/VScode/C#/18-19_6/products.json";
            if (!File.Exists(inputFilePath))
            {
                Console.WriteLine($"Файл {inputFilePath} не найден.");
                return;
            }

            string jsonString = File.ReadAllText(inputFilePath);
            var options = new JsonSerializerOptions{PropertyNameCaseInsensitive = true, WriteIndented = true};

            List<Tovar>? tovars = JsonSerializer.Deserialize<List<Tovar>>(jsonString, options);

            if (tovars == null || tovars.Count == 0)
            {
                Console.WriteLine("База товаров пуста.");
                return;
            }

            Console.WriteLine("БАЗА ТОВАРОВ");
            foreach (var tovar in tovars)
            {
                tovar.PrintInfo();
                Console.WriteLine(" ");
            }

            Console.WriteLine("\n ПРОСРОЧЕННЫЕ ТОВАРЫ (на " + DateTime.Now.ToString("dd.MM.yyyy") + ")");
            var expired = tovars.Where(t => t.IsExpired(DateTime.Now)).ToList();
            if (expired.Count == 0)
            {
                Console.WriteLine("Просроченных товаров нет.");
            }
            else
            {
                foreach (var i in expired)
                {
                    i.PrintInfo();
                    Console.WriteLine(" ");
                }
            }

            Console.WriteLine("\nСОРТИРОВКА ПО ЦЕНЕ");
            tovars.Sort();
            Console.WriteLine("Товары после сортировки по возрастанию цены:");
            foreach (var tovar in tovars)
            {
                tovar.PrintInfo();
                Console.WriteLine(" ");
            }

            string outputFilePath = "/home/polina/VScode/C#/18-19_6/products.json";
            string outputJson = JsonSerializer.Serialize(tovars, options);
            File.WriteAllText(outputFilePath, outputJson);
        }
    }
}