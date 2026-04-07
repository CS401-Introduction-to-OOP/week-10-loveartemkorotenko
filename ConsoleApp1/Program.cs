using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using ConsoleApp1;

class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            var party = new Party
            {
                new Character { Name = "Арагорн", Role = "Воїн", Level = 10, Health = 100, Gold = 150, IsActive = true },
                new Character { Name = "Гендальф", Role = "Маг", Level = 20, Health = 80, Gold = 500, IsActive = true },
                new Character { Name = "Леголас", Role = "Лучник", Level = 12, Health = 90, Gold = 200, IsActive = true },
                new Character { Name = "Боромир", Role = "Воїн", Level = 9, Health = 0, Gold = 100, IsActive = false },
                new Character { Name = "Фродо", Role = "Злодій", Level = 5, Health = 45, Gold = 50, IsActive = true }
            };
            
            var eventLog = new EventLog
            {
                new GameEvent { TurnNumber = 1, Description = "Група увійшла в підземелля", EventType = "Story", StatDelta = 0 },
                new GameEvent { TurnNumber = 2, Description = "Битва з гоблінами!", EventType = "Combat", StatDelta = -15 },
                new GameEvent { TurnNumber = 3, Description = "Знайдено скарб", EventType = "Loot", StatDelta = 100 },
                new GameEvent { TurnNumber = 4, Description = "Пастка! Леголас поранений", EventType = "Combat", StatDelta = -20 }
            };
            
            Console.WriteLine("(foreach)");
            foreach (var hero in party)
            {
                Console.WriteLine($"- {hero.Name} ({hero.Role}), Рівень: {hero.Level}, HP: {hero.Health}");
            }
            
            Console.WriteLine("\nYIELD");
            Console.WriteLine("Активні персонажі:");
            foreach (var hero in party.GetActiveCharacters())
            {
                Console.WriteLine($"- {hero.Name}");
            }

            Console.WriteLine("\nCombat:");
            foreach (var ev in eventLog.GetEventsByType("Combat"))
            {
                Console.WriteLine($"- Хід {ev.TurnNumber}: {ev.Description}");
            }

            Console.WriteLine("\nLINQ");
            
            var highLevelHeroes = party
                .Where(c => c.Level >= 10)
                .OrderByDescending(c => c.Level);
            
            Console.WriteLine("Персонажі 10+ рівня (відсортовані):");
            foreach (var hero in highLevelHeroes)
                Console.WriteLine($"- {hero.Name} (Рівень {hero.Level})");
            
            var heroNames = party.Select(c => c.Name).ToList();
            Console.WriteLine($"\nІмена всіх героїв: {string.Join(", ", heroNames)}");
            
            var maxGold = party.Max(c => c.Gold);
            var activeCount = party.Count(c => c.IsActive);
            var avgLevel = party.Average(c => c.Level);
            
            Console.WriteLine($"\nАгрегація:");
            Console.WriteLine($"- Максимальна кількість золота у персонажа: {maxGold}");
            Console.WriteLine($"- Кількість активних героїв: {activeCount}");
            Console.WriteLine($"- Середній рівень групи: {avgLevel:F1}");
            
            Console.WriteLine("\nГрупування за класом (роллю):");
            var groupedByRole = party.GroupBy(c => c.Role);
            foreach (var group in groupedByRole)
            {
                Console.WriteLine($"Роль: {group.Key}");
                foreach (var hero in group)
                {
                    Console.WriteLine($"  -> {hero.Name}");
                }
            }

        }
    }
