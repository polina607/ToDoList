// Сервис-слой для работы с задачами.
// Инкапсулирует операции: загрузка, сохранение, добавление,
// удаление и пересортировка


using System.Collections.Generic;
using System.ComponentModel;   // BindingList
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Services
{
    public class TaskService
    {
        private readonly ITaskRepository _repo;

        public TaskService(ITaskRepository repo)
        {
            _repo = repo;
        }

        // Загрузить задачи из хранилища и вернуть
        // отсортированный BindingList для привязки к UI.
        public BindingList<TodoItem> LoadTasks()
        {
            var list = _repo.Load();                  // List<TodoItem>
            var sorted = TaskSorter.Sort(list);       // сортировка по правилу
            return new BindingList<TodoItem>(sorted); 
        }

        // Сохранить текущий набор задач.
        public void Save(IEnumerable<TodoItem> tasks) => _repo.Save(tasks);

        // Добавить задачу и сразу сохранить.
        public void AddTask(BindingList<TodoItem> tasks, TodoItem item)
        {
            tasks.Add(item);
            Save(tasks);
        }

        // Удалить набор задач и сразу сохранить.
        public void RemoveTasks(BindingList<TodoItem> tasks, IEnumerable<TodoItem> toRemove)
        {
            foreach (var t in toRemove)
                tasks.Remove(t);

            Save(tasks);
        }

        // Пересортировать список задач на месте так, чтобы
        // привязка (DataGridView) сохранилась.
        public void Resort(BindingList<TodoItem> tasks)
        {
            var sorted = TaskSorter.Sort(tasks);

            tasks.RaiseListChangedEvents = false;
            try
            {
                tasks.Clear();
                foreach (var t in sorted)
                    tasks.Add(t);
            }
            finally
            {
                tasks.RaiseListChangedEvents = true;
                tasks.ResetBindings();
            }
        }
    }
}
