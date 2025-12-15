using EducationCenter6.Common.Enums;
using EducationCenter6.Infrastructure;
using EducationCenter6.Infrastructure.Entities;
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
    public partial class FormSalary : Form
    {
        private readonly EducationCenterDbContext _context;
        public FormSalary(EducationCenterDbContext context)
        {
            _context = context;
            InitializeComponent();
            InitializeComboBox();
            InitializeDataGridview();
        }

        private Label labelSalaryTitle;

        private void InitializeComboBox()
        {
            comboBoxJobType.DataSource =
                Enum.GetValues(typeof(JobTypeEnum));
        }

        private void InitializeDataGridview()
        {
            dataGridViewSalary.RowHeadersVisible = false;

            try
            {
                var listSalary = _context.Salaries
                    .OrderBy(s => s.Position)
                    .ToList();
                if (listSalary != null && listSalary.Count > 0)
                {
                    dataGridViewSalary.DataSource = listSalary;
                }
            }
            catch (Exception ex)
            { }

        }
        private void InitializeComponent()
        {
            components = new Container();
            labelSalaryTitle = new Label();
            labelLevel = new Label();
            textBoxLevel = new TextBox();
            textBoxCoefficient = new TextBox();
            labelCoefficient = new Label();
            textBoxUnitSalary = new TextBox();
            labelUnitSalary = new Label();
            labelJobType = new Label();
            comboBoxJobType = new ComboBox();
            buttonSubmit = new Button();
            dataGridViewSalary = new DataGridView();
            positionDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            levelDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            coefficientDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            unitSalaryDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            typeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            salaryBindingSource = new BindingSource(components);
            administratorBindingSource = new BindingSource(components);
            panel1 = new Panel();
            buttonSubjectAssignmentForm = new Button();
            buttonTeacherForm = new Button();
            buttonSalaryForm = new Button();
            buttonSubjectForm = new Button();
            ((ISupportInitialize)dataGridViewSalary).BeginInit();
            ((ISupportInitialize)salaryBindingSource).BeginInit();
            ((ISupportInitialize)administratorBindingSource).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // labelSalaryTitle
            // 
            labelSalaryTitle.AutoSize = true;
            labelSalaryTitle.Font = new Font("Segoe UI", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSalaryTitle.ForeColor = SystemColors.Highlight;
            labelSalaryTitle.Location = new Point(629, 54);
            labelSalaryTitle.Name = "labelSalaryTitle";
            labelSalaryTitle.Size = new Size(330, 71);
            labelSalaryTitle.TabIndex = 0;
            labelSalaryTitle.Text = "Salary Form";
            // 
            // labelLevel
            // 
            labelLevel.AutoSize = true;
            labelLevel.Location = new Point(67, 168);
            labelLevel.Name = "labelLevel";
            labelLevel.Size = new Size(69, 32);
            labelLevel.TabIndex = 1;
            labelLevel.Text = "Level";
            // 
            // textBoxLevel
            // 
            textBoxLevel.Location = new Point(218, 165);
            textBoxLevel.Name = "textBoxLevel";
            textBoxLevel.Size = new Size(423, 39);
            textBoxLevel.TabIndex = 2;
            // 
            // textBoxCoefficient
            // 
            textBoxCoefficient.Location = new Point(218, 222);
            textBoxCoefficient.Name = "textBoxCoefficient";
            textBoxCoefficient.Size = new Size(423, 39);
            textBoxCoefficient.TabIndex = 4;
            // 
            // labelCoefficient
            // 
            labelCoefficient.AutoSize = true;
            labelCoefficient.Location = new Point(67, 225);
            labelCoefficient.Name = "labelCoefficient";
            labelCoefficient.Size = new Size(130, 32);
            labelCoefficient.TabIndex = 3;
            labelCoefficient.Text = "Coefficient";
            // 
            // textBoxUnitSalary
            // 
            textBoxUnitSalary.Location = new Point(218, 283);
            textBoxUnitSalary.Name = "textBoxUnitSalary";
            textBoxUnitSalary.Size = new Size(423, 39);
            textBoxUnitSalary.TabIndex = 6;
            // 
            // labelUnitSalary
            // 
            labelUnitSalary.AutoSize = true;
            labelUnitSalary.Location = new Point(67, 286);
            labelUnitSalary.Name = "labelUnitSalary";
            labelUnitSalary.Size = new Size(128, 32);
            labelUnitSalary.TabIndex = 5;
            labelUnitSalary.Text = "Unit Salary";
            // 
            // labelJobType
            // 
            labelJobType.AutoSize = true;
            labelJobType.Location = new Point(67, 351);
            labelJobType.Name = "labelJobType";
            labelJobType.Size = new Size(109, 32);
            labelJobType.TabIndex = 7;
            labelJobType.Text = "Job Type";
            // 
            // comboBoxJobType
            // 
            comboBoxJobType.FormattingEnabled = true;
            comboBoxJobType.Location = new Point(218, 348);
            comboBoxJobType.Name = "comboBoxJobType";
            comboBoxJobType.Size = new Size(423, 40);
            comboBoxJobType.TabIndex = 8;
            // 
            // buttonSubmit
            // 
            buttonSubmit.Location = new Point(315, 443);
            buttonSubmit.Name = "buttonSubmit";
            buttonSubmit.Size = new Size(150, 46);
            buttonSubmit.TabIndex = 9;
            buttonSubmit.Text = "Submit";
            buttonSubmit.UseVisualStyleBackColor = true;
            buttonSubmit.Click += CreateSalary;
            // 
            // dataGridViewSalary
            // 
            dataGridViewSalary.AutoGenerateColumns = false;
            dataGridViewSalary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSalary.Columns.AddRange(new DataGridViewColumn[] { positionDataGridViewTextBoxColumn, levelDataGridViewTextBoxColumn, coefficientDataGridViewTextBoxColumn, unitSalaryDataGridViewTextBoxColumn, typeDataGridViewTextBoxColumn });
            dataGridViewSalary.DataSource = salaryBindingSource;
            dataGridViewSalary.Location = new Point(674, 167);
            dataGridViewSalary.Name = "dataGridViewSalary";
            dataGridViewSalary.RowHeadersWidth = 82;
            dataGridViewSalary.Size = new Size(944, 300);
            dataGridViewSalary.TabIndex = 10;
            // 
            // positionDataGridViewTextBoxColumn
            // 
            positionDataGridViewTextBoxColumn.DataPropertyName = "Position";
            positionDataGridViewTextBoxColumn.HeaderText = "Position";
            positionDataGridViewTextBoxColumn.MinimumWidth = 10;
            positionDataGridViewTextBoxColumn.Name = "positionDataGridViewTextBoxColumn";
            positionDataGridViewTextBoxColumn.Width = 200;
            // 
            // levelDataGridViewTextBoxColumn
            // 
            levelDataGridViewTextBoxColumn.DataPropertyName = "Level";
            levelDataGridViewTextBoxColumn.HeaderText = "Level";
            levelDataGridViewTextBoxColumn.MinimumWidth = 10;
            levelDataGridViewTextBoxColumn.Name = "levelDataGridViewTextBoxColumn";
            levelDataGridViewTextBoxColumn.Width = 200;
            // 
            // coefficientDataGridViewTextBoxColumn
            // 
            coefficientDataGridViewTextBoxColumn.DataPropertyName = "Coefficient";
            coefficientDataGridViewTextBoxColumn.HeaderText = "Coefficient";
            coefficientDataGridViewTextBoxColumn.MinimumWidth = 10;
            coefficientDataGridViewTextBoxColumn.Name = "coefficientDataGridViewTextBoxColumn";
            coefficientDataGridViewTextBoxColumn.Width = 200;
            // 
            // unitSalaryDataGridViewTextBoxColumn
            // 
            unitSalaryDataGridViewTextBoxColumn.DataPropertyName = "UnitSalary";
            unitSalaryDataGridViewTextBoxColumn.HeaderText = "UnitSalary";
            unitSalaryDataGridViewTextBoxColumn.MinimumWidth = 10;
            unitSalaryDataGridViewTextBoxColumn.Name = "unitSalaryDataGridViewTextBoxColumn";
            unitSalaryDataGridViewTextBoxColumn.Width = 200;
            // 
            // typeDataGridViewTextBoxColumn
            // 
            typeDataGridViewTextBoxColumn.DataPropertyName = "Type";
            typeDataGridViewTextBoxColumn.HeaderText = "Type";
            typeDataGridViewTextBoxColumn.MinimumWidth = 10;
            typeDataGridViewTextBoxColumn.Name = "typeDataGridViewTextBoxColumn";
            typeDataGridViewTextBoxColumn.Width = 200;
            // 
            // salaryBindingSource
            // 
            salaryBindingSource.DataSource = typeof(Salary);
            // 
            // administratorBindingSource
            // 
            administratorBindingSource.DataSource = typeof(Administrator);
            // 
            // panel1
            // 
            panel1.Controls.Add(buttonSubjectAssignmentForm);
            panel1.Controls.Add(buttonTeacherForm);
            panel1.Controls.Add(buttonSalaryForm);
            panel1.Controls.Add(buttonSubjectForm);
            panel1.Location = new Point(1, 913);
            panel1.Name = "panel1";
            panel1.Size = new Size(1629, 110);
            panel1.TabIndex = 11;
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
            buttonSubjectAssignmentForm.Click += OpenSubjectAssignmentForm;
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
            buttonTeacherForm.Click += OpenTeacherAdminStudentForm;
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
            buttonSalaryForm.Click += OpenSalaryForm;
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
            buttonSubjectForm.Click += OpenSubjectForm;
            // 
            // FormSalary
            // 
            ClientSize = new Size(1630, 1023);
            Controls.Add(panel1);
            Controls.Add(dataGridViewSalary);
            Controls.Add(buttonSubmit);
            Controls.Add(comboBoxJobType);
            Controls.Add(labelJobType);
            Controls.Add(textBoxUnitSalary);
            Controls.Add(labelUnitSalary);
            Controls.Add(textBoxCoefficient);
            Controls.Add(labelCoefficient);
            Controls.Add(textBoxLevel);
            Controls.Add(labelLevel);
            Controls.Add(labelSalaryTitle);
            Name = "FormSalary";
            Text = "Salary Form";
            ((ISupportInitialize)dataGridViewSalary).EndInit();
            ((ISupportInitialize)salaryBindingSource).EndInit();
            ((ISupportInitialize)administratorBindingSource).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelLevel;
        private TextBox textBoxLevel;
        private TextBox textBoxCoefficient;
        private Label labelCoefficient;
        private TextBox textBoxUnitSalary;
        private Label labelUnitSalary;
        private Label labelJobType;
        private ComboBox comboBoxJobType;
        private Button buttonSubmit;

        /// <summary>
        /// Tạo dữ liệu lương
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CreateSalary(object sender, EventArgs e)
        {
            //=== Step 1: Get form data===//
            var levelString = textBoxLevel.Text?.Trim();
            var level = int.Parse(levelString);

            var coefficientString = textBoxCoefficient.Text?.Trim();
            var coefficient = float.Parse(coefficientString);

            var unitSalaryString = textBoxUnitSalary.Text?.Trim();
            var unitSalary = double.Parse(unitSalaryString);

            var type = comboBoxJobType.SelectedValue;

            //=== Step 2: Add data to Database ===//
            var count = _context.Salaries.Count();
            var newSalary = new Salary
            {
                Level = level,
                Coefficient = coefficient,
                UnitSalary = unitSalary,
                Type = (JobTypeEnum)type,
                Position = count + 1
            };
            _context.Salaries.Add(newSalary);
            _context.SaveChanges();

            //=== Step 3: Inform to user ===//
            MessageBox.Show("Thêm thành công");

            //=== Step 5: Reset Form ===//
            textBoxLevel.Text = "";
            textBoxCoefficient.Text = "";
            textBoxUnitSalary.Text = "";
            //comboBoxJobType.SelectedValue = JobTypeEnum.Unemployed;
            InitializeComboBox();

            //=== Step 6: Reload DataGridview data===//
            InitializeDataGridview();
        }


        private DataGridView dataGridViewSalary;
        private DataGridViewTextBoxColumn positionDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn levelDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn coefficientDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn unitSalaryDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn typeDataGridViewTextBoxColumn;
        private BindingSource salaryBindingSource;
        private IContainer components;
        private BindingSource administratorBindingSource;



        private Panel panel1;
        private Button buttonSalaryForm;
        private Button buttonSubjectForm;
        private Button buttonSubjectAssignmentForm;
        private Button buttonTeacherForm;


        private void OpenSubjectForm(object sender, EventArgs e)
        {
            //=== THIS is currently  FormSalary ==//
            this.Hide();
            if (Program.formSubject == null)
            {
                Program.formSubject = new FormSubject(_context);
            }

            Program.formSubject.Location = this.Location;
            Program.formSubject.StartPosition = FormStartPosition.Manual;
            Program.formSubject.FormClosing += delegate
            {
                //=== If Form Salary is closed then open FormSubject ===//
                Program.formSalary.Close();
                Program.formTeacher.Close();
                Program.formSubjectAssignment.Close();
            };
            Program.formSubject.Show();
            //this.Close();

        }

        private void OpenTeacherAdminStudentForm(object sender, EventArgs e)
        {
            //=== THIS is currently  FormSalary ==//
            this.Hide();
            if (Program.formTeacher == null)
            {
                Program.formTeacher = new FormTeacher(_context);
            }
            Program.formTeacher.Location = this.Location;
            Program.formTeacher.StartPosition = FormStartPosition.Manual;
            Program.formTeacher.FormClosing += delegate
            {
                //=== If Form Salary is closed then open FormTeacher ===//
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
                //=== If Form Salary is closed then open Form Subject Assignment ===//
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
                //=== Reopen Form Salary ===//
                Program.formSubjectAssignment.Close();
                Program.formSubject.Close();
                Program.formTeacher.Close();
            };
            Program.formSalary.Show();
        }
    }
}
