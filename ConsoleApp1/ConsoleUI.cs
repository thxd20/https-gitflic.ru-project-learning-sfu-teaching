using System;

namespace Lab3
{
    public class ConsoleUI
    {
        public string Ask(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }

        public void Show(string text) => Console.WriteLine(text);
        public void ShowWork(Work work) => Console.WriteLine(work.Describe());
    }
}
