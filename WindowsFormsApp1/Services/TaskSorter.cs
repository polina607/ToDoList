// Единое место для логики сортировки задач.

using System;
using System.Collections.Generic;
using System.Linq;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Services
{
    public static class TaskSorter
    {
        public static List<TodoItem> Sort(IEnumerable<TodoItem> source)
        {
            return source
                .OrderBy(t => t.IsDone) // false (активные) выше true (выполненные)
                .ThenBy(t => t.DueDate)
                .ThenBy(t => t.Title, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }
    }
}
