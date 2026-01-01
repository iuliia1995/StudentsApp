using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace StudentsApp
{
    public partial class MainForm : Form
    {
        private List<Student> students = new List<Student>();
        private const int PENSION_AGE = 65;

        public MainForm()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFirstName.Text) ||
                string.IsNullOrEmpty(txtLastName.Text) ||
                string.IsNullOrEmpty(txtMiddleName.Text) ||
                string.IsNullOrEmpty(txtAge.Text) ||
                string.IsNullOrEmpty(txtAttendance.Text) ||
                string.IsNullOrEmpty(txtGender.Text))
            {
                MessageBox.Show("поля должны быть заполнены", "ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(txtAge.Text, out int age))
            {
                MessageBox.Show("должено быть число", "ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (age > PENSION_AGE)
            {
                MessageBox.Show($"не может быть больше {PENSION_AGE} лет", "ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtAttendance.Text, out int attendance) ||
                attendance < 0 || attendance > 100)
            {
                MessageBox.Show("посещаемость должена быть от 0 до 100", "ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Student student = new Student
            {
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                MiddleName = txtMiddleName.Text,
                BirthDate = dateTimePicker1.Value.Date,
                Age = age,
                AttendancePercent = attendance,
                Gender = txtGender.Text
            };

            students.Add(student);
            UpdateStudentsList();
            ClearFields();

            MessageBox.Show("добавлен!", "инфа",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateStudentsList()
        {
            listBoxStudents.Items.Clear();
            foreach (var student in students)
            {
                listBoxStudents.Items.Add($"{student.LastName} {student.FirstName} ({student.Age} лет)");
            }
        }

        private void ClearFields()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtMiddleName.Clear();
            txtAge.Clear();
            txtAttendance.Clear();
            txtGender.Clear();
            dateTimePicker1.Value = DateTime.Now.Date;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (listBoxStudents.SelectedIndex >= 0 && listBoxStudents.SelectedIndex < students.Count)
            {
                students.RemoveAt(listBoxStudents.SelectedIndex);
                UpdateStudentsList();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (students.Count == 0)
            {
                MessageBox.Show("добавьте хотя бы одного студента", "предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TableViewForm tableViewForm = new TableViewForm();
            tableViewForm.SetStudents(students);
            tableViewForm.Show();
            this.Hide();
        }
    }
}

