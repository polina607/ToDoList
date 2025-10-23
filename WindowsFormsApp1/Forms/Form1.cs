// Главное окно ToDo приложения.

using System;
using System.Collections.Generic;
using System.ComponentModel;   // BindingList
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1.Forms
{
    public partial class Form1 : Form
    {
        private readonly Timer _autoSaveTimer = new Timer();

        // Привязанная к гриду коллекция задач
        private readonly BindingList<TodoItem> _tasks = new BindingList<TodoItem>();

        // Сервис, инкапсулирующий работу с данными
        private readonly TaskService _service = new TaskService(new JsonTaskRepository());

        // Флаг, чтобы не зациклить снятие выделения
        private bool _isClearingSelection;

        public Form1()
        {
            InitializeComponent();

            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10f);

            // Привязка данных
            dataGridView1.DataSource = _tasks;

            // не может удалять строки через Delete
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.UserDeletingRow += (s, e) => { e.Cancel = true; };

            // Блокируем Enter и Delete вне режима редактирования ячейки
            dataGridView1.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
                else if (e.KeyCode == Keys.Delete && !dataGridView1.IsCurrentCellInEditMode)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            };

            // Сохраняем после завершения редактирования
            dataGridView1.CellEndEdit += (s, e) =>
            {
                _service.Save(_tasks);
                // Отложенная пересортировка
                BeginInvoke(new Action(() => _service.Resort(_tasks)));
            };

            // Для чекбоксов коммитим значение сразу после клика
            dataGridView1.CurrentCellDirtyStateChanged += (_, __) =>
            {
                if (dataGridView1.IsCurrentCellDirty)
                    dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };

            this.FormClosing += (_, __) => _service.Save(_tasks);
            this.FormClosing += (_, __) => _autoSaveTimer.Stop();

            btnAdd.Click += btnAdd_Click;
            btnDelete.Click += btnDelete_Click;


            // Загрузить из JSON в _tasks 
            LoadTasks();

            // Переименовать автоколонки и отформатировать дату
            RenameAutoColumns();

            _autoSaveTimer.Interval = 10_000;
            _autoSaveTimer.Tick += (s, e) =>
            {
                try { _service.Save(_tasks); } 
                catch { } 
            };
            _autoSaveTimer.Start();

            // Сортировка после загрузки
            _service.Resort(_tasks);

            // Выполненные задачи серым цветом
            dataGridView1.CellFormatting += (s, e) =>
            {
                if (e.RowIndex >= 0 && dataGridView1.Rows[e.RowIndex].DataBoundItem is TodoItem t)
                    dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = t.IsDone ? Color.Gray : Color.Black;
            };

            // Снимать выделение в типичных ситуациях
            dataGridView1.DataBindingComplete += (_, __) => DgvClearSelection();
            this.Shown += (_, __) => DgvClearSelection();
            dataGridView1.MouseDown += (s, e) =>
            {
                var hit = dataGridView1.HitTest(e.X, e.Y);
                if (hit.RowIndex < 0 || hit.ColumnIndex < 0) DgvClearSelection();
            };
        }

        // Переименование автосгенерированных колонок, формат даты
        private void RenameAutoColumns()
        {
            if (dataGridView1.Columns["Title"] != null)
                dataGridView1.Columns["Title"].HeaderText = "Задача";

            if (dataGridView1.Columns["DueDate"] != null)
            {
                dataGridView1.Columns["DueDate"].HeaderText = "Дедлайн";
                dataGridView1.Columns["DueDate"].DefaultCellStyle.Format = "d";
            }

            if (dataGridView1.Columns["IsDone"] != null)
                dataGridView1.Columns["IsDone"].HeaderText = "Выполнено";
        }

        // Добавление задачи через модальное окно
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var dlg = new AddTaskDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    var item = new TodoItem
                    {
                        Title = dlg.TaskTitle,
                        DueDate = dlg.TaskDueDate,
                        IsDone = false
                    };

                    _service.AddTask(_tasks, item);
                    _service.Resort(_tasks);
                    DgvClearSelection();
                }
            }
        }

        // Удаление задач с проверкой выделения и подтверждением
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                System.Media.SystemSounds.Beep.Play();
                MessageBox.Show("Сначала выберите одну или несколько задач в таблице.",
                                "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int count = dataGridView1.SelectedRows.Count;
            var confirm = MessageBox.Show(
                $"Удалить выбранные {count} {(count == 1 ? "задачу" : "задачи")}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            // Собираем модели из выделенных строк и удаляем через сервис
            var toRemove = new List<TodoItem>();
            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                if (row.DataBoundItem is TodoItem t) toRemove.Add(t);

            _service.RemoveTasks(_tasks, toRemove);
            DgvClearSelection();
        }

        // Загрузить задачи через сервис в _tasks (с сохранением привязки)
        private void LoadTasks()
        {
            var loaded = _service.LoadTasks(); // BindingList<TodoItem>
            _tasks.RaiseListChangedEvents = false;
            try
            {
                _tasks.Clear();
                foreach (var t in loaded) _tasks.Add(t);
            }
            finally
            {
                _tasks.RaiseListChangedEvents = true;
                _tasks.ResetBindings();
            }
        }

        // Снять выделение и обнулить текущую ячейку, не зацикливаясь
        private void DgvClearSelection()
        {
            if (_isClearingSelection) return;
            _isClearingSelection = true;
            try
            {
                if (dataGridView1.CurrentCell != null)
                    dataGridView1.CurrentCell = null;
                dataGridView1.ClearSelection();
            }
            catch {  }
            finally { _isClearingSelection = false; }
        }
    }
}
