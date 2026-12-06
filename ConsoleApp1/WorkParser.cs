using System;
using System.Globalization;

namespace Lab3
{
    public static class WorkParser
    {
        public static Work Parse(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                throw new WorkFormatException("Строка пустая");

            return ParseFields(line.Split('|'));
        }

        internal static Work ParseFields(string[] fields)
        {
            if (fields.Length < 4)
                throw new WorkFormatException("Нужно минимум 4 поля");

            string type = fields[0].Trim().ToLowerInvariant();
            switch (type)
            {
                case "lab":
                    RequireFieldCount(fields, 4);
                    return new LabWork(RequiredText(fields[1], "студент"),
                        RequiredText(fields[2], "тема"), ParseDate(fields[3]));
                case "course":
                    RequireFieldCount(fields, 5);
                    return new CourseWork(RequiredText(fields[1], "студент"),
                        RequiredText(fields[2], "тема"), ParseDate(fields[3]),
                        RequiredText(fields[4], "руководитель"));
                case "diploma":
                    RequireFieldCount(fields, 6);
                    return new DiplomaWork(RequiredText(fields[1], "студент"),
                        RequiredText(fields[2], "тема"), ParseDate(fields[3]),
                        RequiredText(fields[4], "руководитель"), ParseInt(fields[5], "оценка"));
                case "test":
                    RequireFieldCount(fields, 6);
                    return new TestWork(RequiredText(fields[1], "студент"),
                        RequiredText(fields[2], "тема"), ParseDate(fields[3]),
                        RequiredText(fields[4], "преподаватель"), ParseInt(fields[5], "количество вопросов"));
                default:
                    throw new WorkFormatException($"Неизвестный тип: {type}");
            }
        }

        private static void RequireFieldCount(string[] fields, int expected)
        {
            if (fields.Length != expected)
                throw new WorkFormatException($"Нужно полей: {expected}, получено: {fields.Length}");
        }

        private static string RequiredText(string value, string field)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new WorkFormatException($"Пустое поле «{field}»");
            return value.Trim();
        }

        private static DateTime ParseDate(string value)
        {
            string date = RequiredText(value, "дата");
            if (!DateTime.TryParseExact(date, "yyyy.MM.dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime result))
                throw new WorkFormatException($"Неверная дата: {date}");
            return result;
        }

        private static int ParseInt(string value, string field)
        {
            if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result))
                throw new WorkFormatException($"Неверное число в поле «{field}»: {value}");
            return result;
        }
    }
}
