// Модель данных одной задачи. Используется в BindingList<TodoItem>
// и сериализуется в JSON.


using System;

namespace WindowsFormsApp1.Models
{
    public class TodoItem
    {
        public string Title { get; set; } = string.Empty;

        public DateTime DueDate { get; set; } = DateTime.Today;

        public bool IsDone { get; set; }
    }
}
