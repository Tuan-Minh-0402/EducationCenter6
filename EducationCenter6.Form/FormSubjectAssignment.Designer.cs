using EducationCenter6.Common.Enums;
using EducationCenter6.Common.Objects;
using EducationCenter6.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using System.Windows.Forms;

namespace EducationCenter6.FormApp
{
    partial class FormSubjectAssignment
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelSubjectAssignmentForm = new Label();
            checkedListBoxPeople = new CheckedListBox();
            panel1 = new Panel();
            radioButtonStudent = new RadioButton();
            radioButtonTeacher = new RadioButton();
            comboBoxSubject1 = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            comboBoxSubject2 = new ComboBox();
            buttonAssign = new Button();
            panel2 = new Panel();
            buttonSubjectAssignmentForm = new Button();
            buttonTeacherForm = new Button();
            buttonSalaryForm = new Button();
            buttonSubjectForm = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // labelSubjectAssignmentForm
            // 
            labelSubjectAssignmentForm.AutoSize = true;
            labelSubjectAssignmentForm.Location = new Point(633, 29);
            labelSubjectAssignmentForm.Name = "labelSubjectAssignmentForm";
            labelSubjectAssignmentForm.Size = new Size(213, 32);
            labelSubjectAssignmentForm.TabIndex = 1;
            labelSubjectAssignmentForm.Text = "Assigning Subjects";
            // 
            // checkedListBoxPeople
            // 
            checkedListBoxPeople.FormattingEnabled = true;
            checkedListBoxPeople.Location = new Point(55, 218);
            checkedListBoxPeople.Name = "checkedListBoxPeople";
            checkedListBoxPeople.Size = new Size(860, 184);
            checkedListBoxPeople.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.Controls.Add(radioButtonStudent);
            panel1.Controls.Add(radioButtonTeacher);
            panel1.Location = new Point(55, 101);
            panel1.Name = "panel1";
            panel1.Size = new Size(860, 91);
            panel1.TabIndex = 14;
            // 
            // radioButtonStudent
            // 
            radioButtonStudent.AutoSize = true;
            radioButtonStudent.Location = new Point(317, 22);
            radioButtonStudent.Name = "radioButtonStudent";
            radioButtonStudent.Size = new Size(128, 36);
            radioButtonStudent.TabIndex = 1;
            radioButtonStudent.Text = "Student";
            radioButtonStudent.UseVisualStyleBackColor = true;
            // 
            // radioButtonTeacher
            // 
            radioButtonTeacher.AutoSize = true;
            radioButtonTeacher.Checked = true;
            radioButtonTeacher.Location = new Point(41, 22);
            radioButtonTeacher.Name = "radioButtonTeacher";
            radioButtonTeacher.Size = new Size(127, 36);
            radioButtonTeacher.TabIndex = 0;
            radioButtonTeacher.TabStop = true;
            radioButtonTeacher.Text = "Teacher";
            radioButtonTeacher.UseVisualStyleBackColor = true;
            // 
            // comboBoxSubject1
            // 
            comboBoxSubject1.FormattingEnabled = true;
            comboBoxSubject1.Location = new Point(953, 218);
            comboBoxSubject1.Name = "comboBoxSubject1";
            comboBoxSubject1.Size = new Size(242, 40);
            comboBoxSubject1.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1000, 160);
            label1.Name = "label1";
            label1.Size = new Size(113, 32);
            label1.TabIndex = 16;
            label1.Text = "Subject 1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1273, 160);
            label2.Name = "label2";
            label2.Size = new Size(113, 32);
            label2.TabIndex = 18;
            label2.Text = "Subject 2";
            // 
            // comboBoxSubject2
            // 
            comboBoxSubject2.FormattingEnabled = true;
            comboBoxSubject2.Location = new Point(1226, 218);
            comboBoxSubject2.Name = "comboBoxSubject2";
            comboBoxSubject2.Size = new Size(242, 40);
            comboBoxSubject2.TabIndex = 17;
            // 
            // buttonAssign
            // 
            buttonAssign.Location = new Point(372, 437);
            buttonAssign.Name = "buttonAssign";
            buttonAssign.Size = new Size(150, 46);
            buttonAssign.TabIndex = 19;
            buttonAssign.Text = "Assign";
            buttonAssign.UseVisualStyleBackColor = true;
            buttonAssign.Click += buttonAssign_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(buttonSubjectAssignmentForm);
            panel2.Controls.Add(buttonTeacherForm);
            panel2.Controls.Add(buttonSalaryForm);
            panel2.Controls.Add(buttonSubjectForm);
            panel2.Location = new Point(-59, 582);
            panel2.Name = "panel2";
            panel2.Size = new Size(1629, 110);
            panel2.TabIndex = 20;
            // 
            // buttonSubjectAssignmentForm
            // 
            buttonSubjectAssignmentForm.BackColor = SystemColors.Highlight;
            buttonSubjectAssignmentForm.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSubjectAssignmentForm.ForeColor = SystemColors.ControlLightLight;
            buttonSubjectAssignmentForm.Location = new Point(1202, 25);
            buttonSubjectAssignmentForm.Name = "buttonSubjectAssignmentForm";
            buttonSubjectAssignmentForm.Size = new Size(378, 61);
            buttonSubjectAssignmentForm.TabIndex = 3;
            buttonSubjectAssignmentForm.Text = "Subject Assignment";
            buttonSubjectAssignmentForm.UseVisualStyleBackColor = false;
            // 
            // buttonTeacherForm
            // 
            buttonTeacherForm.BackColor = SystemColors.Highlight;
            buttonTeacherForm.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonTeacherForm.ForeColor = SystemColors.ControlLightLight;
            buttonTeacherForm.Location = new Point(617, 25);
            buttonTeacherForm.Name = "buttonTeacherForm";
            buttonTeacherForm.Size = new Size(533, 61);
            buttonTeacherForm.TabIndex = 2;
            buttonTeacherForm.Text = "Teacher - Admin - Student";
            buttonTeacherForm.UseVisualStyleBackColor = false;
            // 
            // buttonSalaryForm
            // 
            buttonSalaryForm.BackColor = SystemColors.Highlight;
            buttonSalaryForm.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSalaryForm.ForeColor = SystemColors.ControlLightLight;
            buttonSalaryForm.Location = new Point(348, 21);
            buttonSalaryForm.Name = "buttonSalaryForm";
            buttonSalaryForm.Size = new Size(211, 61);
            buttonSalaryForm.TabIndex = 1;
            buttonSalaryForm.Text = "Salary";
            buttonSalaryForm.UseVisualStyleBackColor = false;
            // 
            // buttonSubjectForm
            // 
            buttonSubjectForm.BackColor = SystemColors.Highlight;
            buttonSubjectForm.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSubjectForm.ForeColor = SystemColors.ControlLightLight;
            buttonSubjectForm.Location = new Point(79, 21);
            buttonSubjectForm.Name = "buttonSubjectForm";
            buttonSubjectForm.Size = new Size(211, 61);
            buttonSubjectForm.TabIndex = 0;
            buttonSubjectForm.Text = "Subject";
            buttonSubjectForm.UseVisualStyleBackColor = false;
            // 
            // FormSubjectAssignment
            // 

            buttonSubjectForm.Click += OpenSubjectForm;
            buttonSalaryForm.Click += OpenSalaryForm;
            buttonTeacherForm.Click += OpenTeacherAdminStudentForm;
            buttonSubjectAssignmentForm.Click += OpenSubjectAssignmentForm;

            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1527, 692);
            Controls.Add(panel2);
            Controls.Add(buttonAssign);
            Controls.Add(label2);
            Controls.Add(comboBoxSubject2);
            Controls.Add(label1);
            Controls.Add(comboBoxSubject1);
            Controls.Add(panel1);
            Controls.Add(checkedListBoxPeople);
            Controls.Add(labelSubjectAssignmentForm);
            Name = "FormSubjectAssignment";
            Text = "FormSubjectAssignment";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        /// <summary>
        /// Previous version of InitialzeCheckbox function (for reference only)
        /// </summary>
        private void InitializeCheckedBoxList()
        {
            checkedListBoxPeople.Items.Clear();

            if (_role == RoleEnum.Teacher)
            {
                var listPeople = _context.Teachers
                    .Select(t => new BaseObject
                    {
                        Text = t.FullName,
                        Value = t.Id
                    })
                    .ToArray();
                //var listPeople = _context.Teachers.ToArray();
                checkedListBoxPeople.Items.AddRange(listPeople);
                //checkedListBoxPeople.DisplayMember = "FullName";

                //checkedListBoxPeople.
            }
            else if (_role == RoleEnum.Student)
            {
                var listPeople = _context.Students
                    .Select(t => new BaseObject
                    {
                        Text = t.FullName,
                        Value = t.Id
                    })
                    .ToArray();
                checkedListBoxPeople.Items.AddRange(listPeople);

            }
            //else if (_role == RoleEnum.Admin)
            //{
            //    var listPeople = _context.Administrators
            //        .Select(t => new BaseObject
            //        {
            //            Text = t.FullName,
            //            Value = t.Id
            //        })
            //        .ToArray();
            //    checkedListBoxPeople.Items.AddRange(listPeople);

            //}
            checkedListBoxPeople.DisplayMember = "Text";

        }

        //private void InitializeCheckedBoxList_V2()
        private void InitializeCheckedBoxList_V2()
        {
            checkedListBoxPeople.Items.Clear();
            checkedListBoxPeople.DisplayMember = "Text";
            switch (_role)
            {
                case RoleEnum.Teacher:
                    var listTeacher = _context.Teachers
                    .Select(t => new BaseObject
                    {
                        Text = t.FullName,
                        Value = t.Id
                    })
                    .ToArray();
                    checkedListBoxPeople.Items.AddRange(listTeacher);
                    break;
                case RoleEnum.Student:
                    var listStudent = _context.Students
                    .Select(t => new BaseObject
                    {
                        Text = t.FullName,
                        Value = t.Id
                    })
                    .ToArray();
                    checkedListBoxPeople.Items.AddRange(listStudent);
                    break;
                case RoleEnum.Admin:
                    //=== Already erased ===//
                    break;
                default:
                    break;
            }
            

        }
        private void OnCheckChanged()
        {
            //=== EventHandler, Arrow Function for Sender and Arguement ===//
            //radioButtonAdmin.CheckedChanged += new System.EventHandler((sender, e) => ShowPeopleByRole(sender, e, RoleEnum.Admin));
            radioButtonTeacher.CheckedChanged += (sender, e) => ShowPeopleByRole(sender, e, RoleEnum.Teacher);
            radioButtonStudent.CheckedChanged += (sender, e) => ShowPeopleByRole(sender, e, RoleEnum.Student);

        }
        private bool InitializeSubjects()
        {
            bool isOK = false;
            var listSubject = _context.Subjects
                .Select(s => new BaseObject
                {
                    Value = s.Id,
                    Text = s.Position + ". " + s.Name,
                })
                .ToList();
            comboBoxSubject1.DataSource = listSubject;
            comboBoxSubject1.DisplayMember = "Text";

            //=== Add to select a field in Subject 1 without affecting Subject 2 ===//
            comboBoxSubject2.BindingContext = new BindingContext();
            var listSubject2 = listSubject;
            comboBoxSubject2.DataSource = listSubject2;
            comboBoxSubject2.DisplayMember = "Text";

            isOK = true;
            return isOK;
        }
        #endregion

        private void ShowPeopleByRole(object sender, EventArgs e, RoleEnum role)
        {
            _role = role;
            InitializeCheckedBoxList();
        }
        private Label labelSubjectAssignmentForm;
        private CheckedListBox checkedListBoxPeople;
        private Panel panel1;
        private RadioButton radioButtonStudent;
        private RadioButton radioButtonTeacher;
        private ComboBox comboBoxSubject1;
        private Label label1;
        private Label label2;
        private ComboBox comboBoxSubject2;
        private Button buttonAssign;
        private Panel panel2;
        private Button buttonSubjectAssignmentForm;
        private Button buttonTeacherForm;
        private Button buttonSalaryForm;
        private Button buttonSubjectForm;
    }
}