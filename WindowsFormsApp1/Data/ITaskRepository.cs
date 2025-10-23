// Контракт хранилища задач.


using System.Collections.Generic;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Data
{
    public interface ITaskRepository
    {
        // Загрузить все задачи
        List<TodoItem> Load();

        // Сохранить все задачи
        void Save(IEnumerable<TodoItem> tasks);
    }
}
