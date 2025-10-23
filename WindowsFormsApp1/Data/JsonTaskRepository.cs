// Реализация ITaskRepository через JSON-файл.
// Создаёт папку при необходимости, устойчив к ошибкам.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using WindowsFormsApp1.Infrastructure;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Data
{
    public class JsonTaskRepository : ITaskRepository
    {
        private readonly string _dir = AppPaths.AppDataDir;
        private readonly string _file = AppPaths.TasksFilePath;

        public List<TodoItem> Load()
        {
            try
            {
                if (!Directory.Exists(_dir)) Directory.CreateDirectory(_dir);
                if (!File.Exists(_file)) return new List<TodoItem>();

                var json = File.ReadAllText(_file, Encoding.UTF8);
                return JsonConvert.DeserializeObject<List<TodoItem>>(json) ?? new List<TodoItem>();
            }
            catch
            {
                // При любой ошибке — пустой список, чтобы не падать в UI
                return new List<TodoItem>();
            }
        }

        public void Save(IEnumerable<TodoItem> tasks)
        {
            try
            {
                if (!Directory.Exists(_dir)) Directory.CreateDirectory(_dir);

                var json = JsonConvert.SerializeObject(tasks, Formatting.Indented);
                File.WriteAllText(_file, json, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Save error: " + ex.Message);
            }
        }
    }
}
