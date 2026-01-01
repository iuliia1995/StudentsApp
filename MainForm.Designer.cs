using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace StudentsApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtMiddleName = new TextBox();
            txtAge = new TextBox();
            txtAttendance = new TextBox();
            txtGender = new TextBox();
            dateTimePicker1 = new DateTimePicker(); // ИЗМЕНИТЬ ТУТ
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label1 = new Label();
            btnAdd = new Button();
            btnRemove = new Button();
            btnNext = new Button();
            listBoxStudents = new ListBox(); // ДОБАВИТЬ
            SuspendLayout();
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(155, 56);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(100, 23);
            txtFirstName.TabIndex = 0;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(155, 105);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(100, 23);
            txtLastName.TabIndex = 1;
            // 
            // txtMiddleName
            // 
            txtMiddleName.Location = new Point(155, 149);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(100, 23);
            txtMiddleName.TabIndex = 2;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(155, 198);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(100, 23);
            txtAge.TabIndex = 3;
            // 
            // txtAttendance
            // 
            txtAttendance.Location = new Point(155, 253);
            txtAttendance.Name = "txtAttendance";
            txtAttendance.Size = new Size(100, 23);
            txtAttendance.TabIndex = 4;
            // 
            // txtGender
            // 
            txtGender.Location = new Point(155, 302);
            txtGender.Name = "txtGender";
            txtGender.Size = new Size(100, 23);
            txtGender.TabIndex = 5;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(155, 355);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(100, 23);
            dateTimePicker1.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 108);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 8;
            label2.Text = "Фамилия";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(41, 152);
            label3.Name = "label3";
            label3.Size = new Size(58, 15);
            label3.TabIndex = 9;
            label3.Text = "Отчество";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 201);
            label4.Name = "label4";
            label4.Size = new Size(50, 15);
            label4.TabIndex = 10;
            label4.Text = "Возраст";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(41, 256);
            label5.Name = "label5";
            label5.Size = new Size(103, 15);
            label5.TabIndex = 11;
            label5.Text = "% посещаемости";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(41, 305);
            label6.Name = "label6";
            label6.Size = new Size(30, 15);
            label6.TabIndex = 12;
            label6.Text = "Пол";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(41, 358);
            label7.Name = "label7";
            label7.Size = new Size(90, 15);
            label7.TabIndex = 13;
            label7.Text = "Дата рождения";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ImageAlign = ContentAlignment.MiddleRight;
            label1.Location = new Point(41, 59);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 15;
            label1.Text = "Имя";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(328, 55);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 16;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click; 
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(328, 104);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(75, 23);
            btnRemove.TabIndex = 17;
            btnRemove.Text = "Удалить";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(328, 152);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(75, 23);
            btnNext.TabIndex = 18;
            btnNext.Text = "Далее";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // listBoxStudents
            // 
            listBoxStudents.FormattingEnabled = true;
            listBoxStudents.ItemHeight = 15;
            listBoxStudents.Location = new Point(450, 56);
            listBoxStudents.Name = "listBoxStudents";
            listBoxStudents.Size = new Size(300, 319);
            listBoxStudents.TabIndex = 19;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listBoxStudents); 
            Controls.Add(btnNext);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(label1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dateTimePicker1);
            Controls.Add(txtGender);
            Controls.Add(txtAttendance);
            Controls.Add(txtAge);
            Controls.Add(txtMiddleName);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Name = "MainForm";
            Text = "Добавление студентов";
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtMiddleName;
        private TextBox txtAge;
        private TextBox txtAttendance;
        private TextBox txtGender;
        private DateTimePicker dateTimePicker1; 
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label1;
        private Button btnAdd;
        private Button btnRemove;
        private Button btnNext;
        private ListBox listBoxStudents; 
    }
}