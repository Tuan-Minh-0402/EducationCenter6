using EducationCenter6.Common.Enums;
using EducationCenter6.Infrastructure;

namespace EducationCenter6.FormApp
{
    partial class FormTeacher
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
            components = new System.ComponentModel.Container();
            labelForm = new Label();
            labelFullName = new Label();
            textBoxFullName = new TextBox();
            label1 = new Label();
            datePickerDateOfBirth = new DateTimePicker();
            labelPhone = new Label();
            textBoxPhone = new TextBox();
            textBoxEmail = new TextBox();
            labelEmail = new Label();
            buttonSubmit = new Button();
            labelRole = new Label();
            comboBoxRole = new ComboBox();
            dataGridViewList = new DataGridView();
            idDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            fullNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            phoneDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            emailDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dateOfBirthDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            roleDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            positionDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ageDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ColumnEdit = new DataGridViewButtonColumn();
            teacherBindingSource = new BindingSource(components);
            panel1 = new Panel();
            radioButtonAdmin = new RadioButton();
            radioButtonStudent = new RadioButton();
            radioButtonTeacher = new RadioButton();
            buttonSubjectDetails = new Button();
            panel2 = new Panel();
            buttonSubjectAssignmentForm = new Button();
            buttonTeacherForm = new Button();
            buttonSalaryForm = new Button();
            buttonSubjectForm = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)teacherBindingSource).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // labelForm
            // 
            labelForm.AutoSize = true;
            labelForm.Location = new Point(297, 34);
            labelForm.Name = "labelForm";
            labelForm.Size = new Size(158, 32);
            labelForm.TabIndex = 0;
            labelForm.Text = "Teacher Form";
            // 
            // labelFullName
            // 
            labelFullName.AutoSize = true;
            labelFullName.Location = new Point(45, 110);
            labelFullName.Name = "labelFullName";
            labelFullName.Size = new Size(123, 32);
            labelFullName.TabIndex = 1;
            labelFullName.Text = "Full Name";
            // 
            // textBoxFullName
            // 
            textBoxFullName.Location = new Point(297, 110);
            textBoxFullName.Name = "textBoxFullName";
            textBoxFullName.Size = new Size(528, 39);
            textBoxFullName.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(45, 189);
            label1.Name = "label1";
            label1.Size = new Size(150, 32);
            label1.TabIndex = 3;
            label1.Text = "Date of Birth";
            // 
            // datePickerDateOfBirth
            // 
            datePickerDateOfBirth.Location = new Point(297, 189);
            datePickerDateOfBirth.Name = "datePickerDateOfBirth";
            datePickerDateOfBirth.Size = new Size(528, 39);
            datePickerDateOfBirth.TabIndex = 4;
            // 
            // labelPhone
            // 
            labelPhone.AutoSize = true;
            labelPhone.Location = new Point(55, 266);
            labelPhone.Name = "labelPhone";
            labelPhone.Size = new Size(82, 32);
            labelPhone.TabIndex = 5;
            labelPhone.Text = "Phone";
            // 
            // textBoxPhone
            // 
            textBoxPhone.Location = new Point(297, 266);
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(528, 39);
            textBoxPhone.TabIndex = 6;
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(297, 344);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(528, 39);
            textBoxEmail.TabIndex = 8;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Location = new Point(55, 344);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(71, 32);
            labelEmail.TabIndex = 7;
            labelEmail.Text = "Email";
            // 
            // buttonSubmit
            // 
            buttonSubmit.Location = new Point(456, 564);
            buttonSubmit.Name = "buttonSubmit";
            buttonSubmit.Size = new Size(150, 46);
            buttonSubmit.TabIndex = 9;
            buttonSubmit.Text = "Submit";
            buttonSubmit.UseVisualStyleBackColor = true;
            buttonSubmit.Click += buttonSubmit_Click;
            // 
            // labelRole
            // 
            labelRole.AutoSize = true;
            labelRole.Location = new Point(55, 429);
            labelRole.Name = "labelRole";
            labelRole.Size = new Size(60, 32);
            labelRole.TabIndex = 10;
            labelRole.Text = "Role";
            // 
            // comboBoxRole
            // 
            comboBoxRole.FormattingEnabled = true;
            comboBoxRole.Location = new Point(297, 419);
            comboBoxRole.Name = "comboBoxRole";
            comboBoxRole.Size = new Size(528, 40);
            comboBoxRole.TabIndex = 11;
            // 
            // dataGridViewList
            // 
            dataGridViewList.AutoGenerateColumns = false;
            dataGridViewList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewList.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn, fullNameDataGridViewTextBoxColumn, phoneDataGridViewTextBoxColumn, emailDataGridViewTextBoxColumn, dateOfBirthDataGridViewTextBoxColumn, roleDataGridViewTextBoxColumn, positionDataGridViewTextBoxColumn, ageDataGridViewTextBoxColumn, ColumnEdit });
            dataGridViewList.DataSource = teacherBindingSource;
            dataGridViewList.Location = new Point(883, 118);
            dataGridViewList.Name = "dataGridViewList";
            dataGridViewList.RowHeadersWidth = 82;
            dataGridViewList.Size = new Size(860, 605);
            dataGridViewList.TabIndex = 12;
            // 
            // idDataGridViewTextBoxColumn
            // 
            idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            idDataGridViewTextBoxColumn.HeaderText = "Id";
            idDataGridViewTextBoxColumn.MinimumWidth = 10;
            idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            idDataGridViewTextBoxColumn.Width = 200;
            // 
            // fullNameDataGridViewTextBoxColumn
            // 
            fullNameDataGridViewTextBoxColumn.DataPropertyName = "FullName";
            fullNameDataGridViewTextBoxColumn.HeaderText = "FullName";
            fullNameDataGridViewTextBoxColumn.MinimumWidth = 10;
            fullNameDataGridViewTextBoxColumn.Name = "fullNameDataGridViewTextBoxColumn";
            fullNameDataGridViewTextBoxColumn.Width = 200;
            // 
            // phoneDataGridViewTextBoxColumn
            // 
            phoneDataGridViewTextBoxColumn.DataPropertyName = "Phone";
            phoneDataGridViewTextBoxColumn.HeaderText = "Phone";
            phoneDataGridViewTextBoxColumn.MinimumWidth = 10;
            phoneDataGridViewTextBoxColumn.Name = "phoneDataGridViewTextBoxColumn";
            phoneDataGridViewTextBoxColumn.Width = 200;
            // 
            // emailDataGridViewTextBoxColumn
            // 
            emailDataGridViewTextBoxColumn.DataPropertyName = "Email";
            emailDataGridViewTextBoxColumn.HeaderText = "Email";
            emailDataGridViewTextBoxColumn.MinimumWidth = 10;
            emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            emailDataGridViewTextBoxColumn.Width = 200;
            // 
            // dateOfBirthDataGridViewTextBoxColumn
            // 
            dateOfBirthDataGridViewTextBoxColumn.DataPropertyName = "DateOfBirth";
            dateOfBirthDataGridViewTextBoxColumn.HeaderText = "DateOfBirth";
            dateOfBirthDataGridViewTextBoxColumn.MinimumWidth = 10;
            dateOfBirthDataGridViewTextBoxColumn.Name = "dateOfBirthDataGridViewTextBoxColumn";
            dateOfBirthDataGridViewTextBoxColumn.Width = 200;
            // 
            // roleDataGridViewTextBoxColumn
            // 
            roleDataGridViewTextBoxColumn.DataPropertyName = "Role";
            roleDataGridViewTextBoxColumn.HeaderText = "Role";
            roleDataGridViewTextBoxColumn.MinimumWidth = 10;
            roleDataGridViewTextBoxColumn.Name = "roleDataGridViewTextBoxColumn";
            roleDataGridViewTextBoxColumn.Width = 200;
            // 
            // positionDataGridViewTextBoxColumn
            // 
            positionDataGridViewTextBoxColumn.DataPropertyName = "Position";
            positionDataGridViewTextBoxColumn.HeaderText = "Position";
            positionDataGridViewTextBoxColumn.MinimumWidth = 10;
            positionDataGridViewTextBoxColumn.Name = "positionDataGridViewTextBoxColumn";
            positionDataGridViewTextBoxColumn.Width = 200;
            // 
            // ageDataGridViewTextBoxColumn
            // 
            ageDataGridViewTextBoxColumn.DataPropertyName = "Age";
            ageDataGridViewTextBoxColumn.HeaderText = "Age";
            ageDataGridViewTextBoxColumn.MinimumWidth = 10;
            ageDataGridViewTextBoxColumn.Name = "ageDataGridViewTextBoxColumn";
            ageDataGridViewTextBoxColumn.Width = 200;
            // 
            // ColumnEdit
            // 
            ColumnEdit.HeaderText = "Edit";
            ColumnEdit.MinimumWidth = 10;
            ColumnEdit.Name = "ColumnEdit";
            ColumnEdit.Text = "Edit";
            ColumnEdit.UseColumnTextForButtonValue = true;
            ColumnEdit.Width = 200;
            // 
            // teacherBindingSource
            // 
            teacherBindingSource.DataSource = typeof(Infrastructure.Entities.Teacher);
            // 
            // panel1
            // 
            panel1.Controls.Add(radioButtonAdmin);
            panel1.Controls.Add(radioButtonStudent);
            panel1.Controls.Add(radioButtonTeacher);
            panel1.Location = new Point(883, 21);
            panel1.Name = "panel1";
            panel1.Size = new Size(860, 91);
            panel1.TabIndex = 13;
            // 
            // radioButtonAdmin
            // 
            radioButtonAdmin.AutoSize = true;
            radioButtonAdmin.Location = new Point(599, 22);
            radioButtonAdmin.Name = "radioButtonAdmin";
            radioButtonAdmin.Size = new Size(115, 36);
            radioButtonAdmin.TabIndex = 2;
            radioButtonAdmin.Text = "Admin";
            radioButtonAdmin.UseVisualStyleBackColor = true;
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
            // buttonSubjectDetails
            // 
            buttonSubjectDetails.Location = new Point(18, 677);
            buttonSubjectDetails.Name = "buttonSubjectDetails";
            buttonSubjectDetails.Size = new Size(150, 46);
            buttonSubjectDetails.TabIndex = 14;
            buttonSubjectDetails.Text = "Subject Details";
            buttonSubjectDetails.UseVisualStyleBackColor = true;
            buttonSubjectDetails.Click += buttonSubjectDetails_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(buttonSubjectAssignmentForm);
            panel2.Controls.Add(buttonTeacherForm);
            panel2.Controls.Add(buttonSalaryForm);
            panel2.Controls.Add(buttonSubjectForm);
            panel2.Location = new Point(45, 755);
            panel2.Name = "panel2";
            panel2.Size = new Size(1629, 110);
            panel2.TabIndex = 15;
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
            // FormTeacher
            // 

            buttonSubjectForm.Click += OpenSubjectForm;
            buttonSalaryForm.Click += OpenSalaryForm;
            buttonTeacherForm.Click += OpenTeacherAdminStudentForm;
            buttonSubjectAssignmentForm.Click += OpenSubjectAssignmentForm;


            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1755, 877);
            Controls.Add(panel2);
            Controls.Add(buttonSubjectDetails);
            Controls.Add(panel1);
            Controls.Add(dataGridViewList);
            Controls.Add(comboBoxRole);
            Controls.Add(labelRole);
            Controls.Add(buttonSubmit);
            Controls.Add(textBoxEmail);
            Controls.Add(labelEmail);
            Controls.Add(textBoxPhone);
            Controls.Add(labelPhone);
            Controls.Add(datePickerDateOfBirth);
            Controls.Add(label1);
            Controls.Add(textBoxFullName);
            Controls.Add(labelFullName);
            Controls.Add(labelForm);
            Name = "FormTeacher";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewList).EndInit();
            ((System.ComponentModel.ISupportInitialize)teacherBindingSource).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private void InitializeComboBox()
        {
            comboBoxRole.DataSource = Enum.GetValues(typeof(RoleEnum));
        }

        private void InitializeDataGridView()
        {
            dataGridViewList.RowHeadersVisible = false;
            //dataGridViewList.Columns["Id"].Visible = false;
            dataGridViewList.Columns[0].Visible = false;
            using (var context = new EducationCenterDbContext())
            {
                var teacherList = context.Teachers.ToList();
                dataGridViewList.DataSource = teacherList;
            }
        }

        private void InitializeDataGridViewByRole(RoleEnum role)
        {
            dataGridViewList.RowHeadersVisible = false;
            //dataGridViewList.Columns["Id"].Visible = false;
            dataGridViewList.Columns[0].Visible = false;
            using (var context = new EducationCenterDbContext())
            {
                if (role == RoleEnum.Teacher)
                {
                    //=== Truy vấn có điều kiện (Ngữ cảnh này không cần Where vẫn đúng) ===//
                    var teacherList = context.Teachers
                        .Where(x => x.Role == role)
                        .ToList();
                    dataGridViewList.DataSource = teacherList;
                }
                else if (role == RoleEnum.Student) { 
                    var studentList = context.Students.ToList();
                    dataGridViewList.DataSource = studentList;
                } else if(role == RoleEnum.Admin)
                {
                    var adminList = context.Administrators.ToList();
                    dataGridViewList.DataSource = adminList;
                }
            }
            dataGridViewList.CellClick -= gridViewEditButton_CellClick;
            dataGridViewList.CellClick += gridViewEditButton_CellClick;
        }
        private void OnCheckChanged()
        {
            //radioButtonAdmin.CheckedChanged += showDataAdmin;
            //radioButtonTeacher.CheckedChanged += showDataTeacher;
            //radioButtonStudent.CheckedChanged += showDataStudent;

            //=== EventHandler, Arrow Function với Sender và Arguement ===//
            radioButtonAdmin.CheckedChanged += new System.EventHandler((sender,  e) => ShowDataByRole(sender, e, RoleEnum.Admin));
            radioButtonTeacher.CheckedChanged += (sender, e) => ShowDataByRole(sender, e, RoleEnum.Teacher);
            radioButtonStudent.CheckedChanged += (sender, e) => ShowDataByRole(sender, e, RoleEnum.Student);

        }
        #endregion

        private Label labelForm;
        private Label labelFullName;
        private TextBox textBoxFullName;
        private Label label1;
        private DateTimePicker datePickerDateOfBirth;
        private Label labelPhone;
        private TextBox textBoxPhone;
        private TextBox textBoxEmail;
        private Label labelEmail;
        private Button buttonSubmit;
        private Label labelRole;
        private ComboBox comboBoxRole;
        private DataGridView dataGridViewList;
        private BindingSource teacherBindingSource;
        private Panel panel1;
        private RadioButton radioButtonAdmin;
        private RadioButton radioButtonStudent;
        private RadioButton radioButtonTeacher;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn fullNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn phoneDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dateOfBirthDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn roleDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn positionDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ageDataGridViewTextBoxColumn;
        private DataGridViewButtonColumn ColumnEdit;
        private Button buttonSubjectDetails;
        private Panel panel2;
        private Button buttonSubjectAssignmentForm;
        private Button buttonTeacherForm;
        private Button buttonSalaryForm;
        private Button buttonSubjectForm;
    }
}
