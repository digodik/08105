using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;

namespace DZ_08_05
{
    record Ice_cream(string Named, string Taste, decimal Amount, bool IsAvailable);

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var iceCreams = new List<Ice_cream>
            {
                new("Magnum", "Chocolate and Vanilla", 42, true),
                new("Feast", "Chocolate", 38, true),
                new("Cornetto", "Chocolate and Vanilla, or Strawberry", 45, false),
                new("Twister", "Lime", 51, false),
                new("Solero", "Mango", 33, true),
                new("Calippo", "Orange", 31, true),
                new("Viennetta", "Chocolate and Vanilla", 39, true),
                new("Drumstick", "Orange", 55, true),
                new("IceCoconut", "Coconut", 36, false)
            };

            Console.WriteLine("--------------------------\n");
            Console.WriteLine("Наївний конвеєр\n");

            var naivne = iceCreams
                .Where(i => i.IsAvailable).ToList()
                .Where(i => i.Amount > 35).ToList()
                .Where(i => i.Taste == "Chocolate" || i.Taste == "Orange" || 
                    i.Taste == "Chocolate and Vanilla").ToList()
                .OrderByDescending(i => i.Amount).ToList()
                .Select(i => new { i.Named, i.Taste, i.Amount }).ToList();

            if (naivne.Count() > 0)
            {
                foreach (var i in naivne)
                    Console.WriteLine($"Назва: {i.Named}\nСмак: {i.Taste}\nЦіна: {i.Amount} грн\n");
            }


            Console.WriteLine("-------------------------------\n");
            Console.WriteLine("Одна матеріалізація\n");

            var oneMateria = iceCreams
                .Where(i => i.IsAvailable &&
                            i.Amount > 35 &&
                            (i.Taste == "Chocolate" || i.Taste == "Orange" || i.Taste == "Chocolate and Vanilla"))
                .OrderByDescending(i => i.Amount)
                .Select(i => new { i.Named, i.Taste, i.Amount })
                .ToList();

            if (oneMateria.Any())
            {
                foreach (var i in oneMateria)
                    Console.WriteLine($"Назва: {i.Named}\nСмак: {i.Taste}\nЦіна: {i.Amount} грн\n");
            }

        }
    }
}