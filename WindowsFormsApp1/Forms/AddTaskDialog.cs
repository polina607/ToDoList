using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public class AddTaskDialog : Form
    {
        private readonly TextBox txtTitle = new TextBox();
        private readonly DateTimePicker dtpDue = new DateTimePicker();
        private readonly Button btnOk = new Button();
        private readonly Button btnCancel = new Button();
        private readonly Label lblTitle = new Label();
        private readonly Label lblDue = new Label();

        public string TaskTitle => txtTitle.Text.Trim();
        public DateTime TaskDueDate => dtpDue.Value.Date;

        public AddTaskDialog()
        {
            Text = "Новая задача";
            Font = new Font("Segoe UI", 10f);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(420, 170);

            lblTitle.Text = "Задача:";
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(16, 18);

            txtTitle.Location = new Point(100, 14);
            txtTitle.Size = new Size(300, 28);

            lblDue.Text = "Дедлайн:";
            lblDue.AutoSize = true;
            lblDue.Location = new Point(16, 62);

            dtpDue.Location = new Point(100, 58);
            dtpDue.Size = new Size(200, 28);
            dtpDue.Format = DateTimePickerFormat.Short;
            dtpDue.Value = DateTime.Today;

            btnOk.Text = "OK";
            btnOk.Size = new Size(100, 32);
            btnOk.Location = new Point(200, 110);
            btnOk.Click += BtnOk_Click;

            btnCancel.Text = "Отмена";
            btnCancel.Size = new Size(100, 32);
            btnCancel.Location = new Point(310, 110);
            btnCancel.DialogResult = DialogResult.Cancel;

            Controls.AddRange(new Control[] { lblTitle, txtTitle, lblDue, dtpDue, btnOk, btnCancel });

            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите текст задачи.", "Пустая задача",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTitle.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
