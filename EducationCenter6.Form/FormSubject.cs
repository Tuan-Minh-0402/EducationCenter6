using EducationCenter6.Infrastructure;
using EducationCenter6.Infrastructure.Entities;
using Microsoft.Identity.Client.NativeInterop;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EducationCenter6.FormApp
{
    public partial class FormSubject : Form
    {
        private readonly EducationCenterDbContext _context;
        public FormSubject(EducationCenterDbContext context)
        {
            _context = context;

            InitializeComponent();
            InitializeSubjectDataGridview();
        }

        private void CreateSubject(object sender, EventArgs e)
        {
            try
            {
                //=== Step 1: Create new Subject ===//
                var name = textBoxName.Text;
                var code = textBoxCode.Text;
                var description = richTextBoxDescription.Text;

                var count = _context.Subjects.Count();
                var newSubject = new Subject
                {
                    Name = name,
                    Code = code,
                    Description = description,
                    Position = count + 1,
                };
                _context.Subjects.Add(newSubject);
                _context.SaveChanges();

                
                //=== Step 2: Inform user ===//
                MessageBox.Show("Added successfully!");

                //=== Step 3: Reset Form ===//

                textBoxName.Text = "";
                textBoxCode.Text = "";
                richTextBoxDescription.Text = "";

                //=== Step 4: Load  DataGridView data ===//
                InitializeSubjectDataGridview();
            }
            catch (Exception)
            {
                MessageBox.Show("An error occured, please try again!");
            }
            
        }

        private void InitializeSubjectDataGridview()
        {
            dataGridViewSubject.RowHeadersVisible = false;
            //dataGridViewSubject.Columns[0].Visible = false;

            var listSubject = _context.Subjects
                .OrderBy(s => s.Position)
                .ToList();
            dataGridViewSubject.DataSource = listSubject;
        }

        private void OpenSubjectForm(object sender, EventArgs e)
        {
            //=== THIS is currently  FormSubject ==//
            this.Hide();
            if (Program.formSubject == null)
            {
                Program.formSubject = new FormSubject(_context);
            }

            Program.formSubject.Location = this.Location;
            Program.formSubject.StartPosition = FormStartPosition.Manual;
            Program.formSubject.FormClosing += delegate
            {
                //=== Reopen Form Subject ===//
                Program.formSalary.Close();
                Program.formTeacher.Close();
                Program.formSubjectAssignment.Close();
            };
            Program.formSubject.Show();
            //this.Close();

        }

        private void OpenTeacherAdminStudentForm(object sender, EventArgs e)
        {
            //=== THIS is currently  FormSubject ==//
            this.Hide();
            if (Program.formTeacher == null)
            {
                Program.formTeacher = new FormTeacher(_context);
            }
            Program.formTeacher.Location = this.Location;
            Program.formTeacher.StartPosition = FormStartPosition.Manual;
            Program.formTeacher.FormClosing += delegate
            {
                //=== If Form Subject is closed then open Form Teacher ===//
                Program.formSalary.Close();
                Program.formSubject.Close();
                Program.formSubjectAssignment.Close();
            };
            Program.formTeacher.Show();
            //this.Close();

        }

        private void OpenSubjectAssignmentForm(object sender, EventArgs e)
        {
            this.Hide();
            if (Program.formSubjectAssignment == null)
            {
                Program.formSubjectAssignment = new FormSubjectAssignment(_context);
            }
            Program.formSubjectAssignment.Location = this.Location;
            Program.formSubjectAssignment.StartPosition = FormStartPosition.Manual;
            Program.formSubjectAssignment.FormClosing += delegate
            {
                //=== If Form Subject is closed then open Form Subject Assignment ===//
                Program.formSalary.Close();
                Program.formSubject.Close();
                Program.formTeacher.Close();
            };
            Program.formSubjectAssignment.Show();
        }

        private void OpenSalaryForm(object sender, EventArgs e)
        {
            this.Hide();
            if (Program.formSalary == null)
            {
                Program.formSalary = new FormSalary(_context);
            }
            Program.formSalary.Location = this.Location;
            Program.formSalary.StartPosition = FormStartPosition.Manual;
            Program.formSalary.FormClosing += delegate
            {
                //=== If Form Subject is closed then open Form Salary ===//
                Program.formSubjectAssignment.Close();
                Program.formSubject.Close();
                Program.formTeacher.Close();
            };
            Program.formSalary.Show();
        }
    }
}
