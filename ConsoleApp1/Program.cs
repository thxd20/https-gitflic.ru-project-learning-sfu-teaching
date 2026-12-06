using System;
using System.IO;
using System.Text;

namespace Lab3
{
    internal static class Program
    {
        private static readonly WorkRepository Repository = new WorkRepository();
        private static readonly ConsoleUI Ui = new ConsoleUI();

        private static int Main(string[] args)
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            if (args.Length != 0)
                return RunFromArguments(args);

            var menu = new Menu(Ui);
            menu.Add("Добавить лабораторную", () => AddManually("lab"));
            menu.Add("Добавить курсовую", () => AddManually("course", "Руководитель: "));
            menu.Add("Добавить дипломную", () => AddManually("diploma", "Руководитель: ", "Оценка: "));
            menu.Add("Добавить контрольную", () => AddManually("test", "Преподаватель: ", "Количество вопросов: "));
            menu.Add("Загрузить из файла", () => LoadFromFile(Ui.Ask("Путь к файлу: ")));
            menu.Add("Загрузить из строки", LoadFromString);
            menu.Add("Показать всё", ShowAll);
            menu.Run();
            return 0;
        }

        private static int RunFromArguments(string[] args)
        {
            if (args.Length == 2 && args[0] == "--import")
                return LoadFromFile(args[1]) ? 0 : 1;

            Console.Error.WriteLine("Использование: ConsoleApp1.exe [--import путь_к_файлу]");
            return 2;
        }

        private static void AddManually(string type, params string[] extraPrompts)
        {
            var fields = new string[4 + extraPrompts.Length];
            fields[0] = type;
            fields[1] = Ui.Ask("Студент: ");
            fields[2] = Ui.Ask("Тема: ");
            fields[3] = Ui.Ask("Дата (гггг.мм.дд): ");
            for (int i = 0; i < extraPrompts.Length; i++)
                fields[4 + i] = Ui.Ask(extraPrompts[i]);

            try
            {
                Repository.Add(WorkParser.ParseFields(fields));
                Ui.Show("Добавлено");
            }
            catch (WorkFormatException ex)
            {
                Ui.Show($"Ошибка: {ex.Message}");
            }
        }

        private static bool LoadFromFile(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                Ui.Show("Укажите путь к файлу.");
                return false;
            }

            try
            {
                int lineNumber = 0;
                int added = 0;
                foreach (string line in File.ReadLines(path))
                {
                    lineNumber++;
                    if (TryAddLine(line, lineNumber))
                        added++;
                }

                Ui.Show($"Добавлено из файла: {added}. Строк с ошибками: {lineNumber - added}.");
                return lineNumber == added;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                       ex is ArgumentException || ex is NotSupportedException)
            {
                Ui.Show($"Не удалось прочитать файл: {ex.Message}");
                return false;
            }
        }

        private static void LoadFromString()
        {
            Ui.Show("Введите строки (пустая — конец):");
            string line;
            while (!string.IsNullOrWhiteSpace(line = Ui.Ask("")))
                TryAddLine(line);
        }

        private static bool TryAddLine(string line, int lineNumber = 0)
        {
            try
            {
                Repository.Add(WorkParser.Parse(line));
                return true;
            }
            catch (WorkFormatException ex)
            {
                string prefix = lineNumber > 0 ? $"Строка {lineNumber}. " : "";
                Ui.Show($"{prefix}Ошибка: {ex.Message}");
                return false;
            }
        }

        private static void ShowAll()
        {
            Ui.Show($"\n=== Всего работ: {Repository.Count} ===");
            foreach (Work work in Repository.GetAll())
                Ui.ShowWork(work);
        }
    }
}
