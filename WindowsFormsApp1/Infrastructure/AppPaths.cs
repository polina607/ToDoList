// Вспомогательный класс с путями приложения (AppData, tasks.json).

using System;
using System.IO;

namespace WindowsFormsApp1.Infrastructure
{
    public static class AppPaths
    {
        // Папка в %AppData%\ToDoList
        public static readonly string AppDataDir =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ToDoList");

        // Полный путь к JSON-файлу с задачами
        public static string TasksFilePath => Path.Combine(AppDataDir, "tasks.json");
    }
}
