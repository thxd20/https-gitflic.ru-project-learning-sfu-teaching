using System;
using System.Collections.Generic;

namespace Lab3
{
    public class Menu
    {
        private readonly List<MenuItem> _items = new List<MenuItem>();
        private readonly ConsoleUI _ui;

        public Menu(ConsoleUI ui)
        {
            _ui = ui;
        }

        public void Add(string title, Action action)
        {
            _items.Add(new MenuItem(title, action));
        }

        public void Run()
        {
            while (true)
            {
                if (!Console.IsOutputRedirected)
                    Console.Clear();

                for (int i = 0; i < _items.Count; i++)
                    _ui.Show($"{i + 1} - {_items[i].Title}");
                _ui.Show($"{_items.Count + 1} - Выход");

                string input = _ui.Ask("\nВаш выбор: ");
                if (input == null)
                    return;

                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= _items.Count + 1)
                {
                    if (choice == _items.Count + 1)
                        return;
                    _items[choice - 1].Run();
                }
                else
                    _ui.Show($"Неверный выбор! Введите число от 1 до {_items.Count + 1}");

                if (!Console.IsInputRedirected)
                {
                    _ui.Show("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey(true);
                }
            }
        }
    }
}
