using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace StudentsApp
{
    public partial class TableViewForm : Form
    {
        public TableViewForm()
        {
            InitializeComponent();
        }

        public void SetStudents(List<Student> students)
        {
            dataGridViewStudents.DataSource = null;
            dataGridViewStudents.DataSource = students;

            dataGridViewStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewStudents.ReadOnly = true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            foreach (Form form in Application.OpenForms)
            {
                if (form is MainForm)
                {
                    form.Show();
                    this.Close();
                    return;
                }
            }

            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Close();
        }
    }
}