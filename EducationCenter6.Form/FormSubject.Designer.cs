namespace EducationCenter6.FormApp
{
    partial class FormSubject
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            labelName = new Label();
            textBoxName = new TextBox();
            labelCode = new Label();
            textBoxCode = new TextBox();
            labelDescription = new Label();
            richTextBoxDescription = new RichTextBox();
            buttonSubmit = new Button();
            dataGridViewSubject = new DataGridView();
            positionDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            nameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            Code = new DataGridViewTextBoxColumn();
            subjectBindingSource1 = new BindingSource(components);
            subjectBindingSource = new BindingSource(components);
            administratorBindingSource = new BindingSource(components);
            panel1 = new Panel();
            buttonSubjectAssignmentForm = new Button();
            buttonTeacherForm = new Button();
            buttonSalaryForm = new Button();
            buttonSubjectForm = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSubject).BeginInit();
            ((System.ComponentModel.ISupportInitialize)subjectBindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)subjectBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)administratorBindingSource).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.HotTrack;
            label1.Location = new Point(415, 71);
            label1.Name = "label1";
            label1.Size = new Size(291, 59);
            label1.TabIndex = 0;
            label1.Text = "Subject Form";
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(74, 204);
            labelName.Name = "labelName";
            labelName.Size = new Size(78, 32);
            labelName.TabIndex = 1;
            labelName.Text = "Name";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(231, 211);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(454, 39);
            textBoxName.TabIndex = 2;
            // 
            // labelCode
            // 
            labelCode.AutoSize = true;
            labelCode.Location = new Point(79, 272);
            labelCode.Name = "labelCode";
            labelCode.Size = new Size(70, 32);
            labelCode.TabIndex = 3;
            labelCode.Text = "Code";
            // 
            // textBoxCode
            // 
            textBoxCode.Location = new Point(231, 273);
            textBoxCode.Name = "textBoxCode";
            textBoxCode.Size = new Size(454, 39);
            textBoxCode.TabIndex = 4;
            // 
            // labelDescription
            // 
            labelDescription.AutoSize = true;
            labelDescription.Location = new Point(74, 343);
            labelDescription.Name = "labelDescription";
            labelDescription.Size = new Size(135, 32);
            labelDescription.TabIndex = 5;
            labelDescription.Text = "Description";
            // 
            // richTextBoxDescription
            // 
            richTextBoxDescription.Location = new Point(227, 346);
            richTextBoxDescription.Name = "richTextBoxDescription";
            richTextBoxDescription.Size = new Size(458, 305);
            richTextBoxDescription.TabIndex = 6;
            richTextBoxDescription.Text = "";
            // 
            // buttonSubmit
            // 
            buttonSubmit.Location = new Point(358, 675);
            buttonSubmit.Name = "buttonSubmit";
            buttonSubmit.Size = new Size(150, 46);
            buttonSubmit.TabIndex = 7;
            buttonSubmit.Text = "Submit";
            buttonSubmit.UseVisualStyleBackColor = true;
            buttonSubmit.Click += CreateSubject;
            // 
            // dataGridViewSubject
            // 
            dataGridViewSubject.AutoGenerateColumns = false;
            dataGridViewSubject.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSubject.Columns.AddRange(new DataGridViewColumn[] { positionDataGridViewTextBoxColumn, nameDataGridViewTextBoxColumn, Code });
            dataGridViewSubject.DataSource = subjectBindingSource1;
            dataGridViewSubject.Location = new Point(707, 211);
            dataGridViewSubject.Name = "dataGridViewSubject";
            dataGridViewSubject.RowHeadersWidth = 82;
            dataGridViewSubject.Size = new Size(681, 440);
            dataGridViewSubject.TabIndex = 8;
            // 
            // positionDataGridViewTextBoxColumn
            // 
            positionDataGridViewTextBoxColumn.DataPropertyName = "Position";
            positionDataGridViewTextBoxColumn.HeaderText = "Position";
            positionDataGridViewTextBoxColumn.MinimumWidth = 10;
            positionDataGridViewTextBoxColumn.Name = "positionDataGridViewTextBoxColumn";
            positionDataGridViewTextBoxColumn.Width = 200;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            nameDataGridViewTextBoxColumn.HeaderText = "Name";
            nameDataGridViewTextBoxColumn.MinimumWidth = 10;
            nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            nameDataGridViewTextBoxColumn.Width = 200;
            // 
            // Code
            // 
            Code.DataPropertyName = "Code";
            Code.HeaderText = "Code";
            Code.MinimumWidth = 10;
            Code.Name = "Code";
            Code.Width = 200;
            // 
            // subjectBindingSource1
            // 
            subjectBindingSource1.DataSource = typeof(Infrastructure.Entities.Subject);
            // 
            // subjectBindingSource
            // 
            subjectBindingSource.DataSource = typeof(Infrastructure.Entities.Subject);
            // 
            // administratorBindingSource
            // 
            administratorBindingSource.DataSource = typeof(Infrastructure.Entities.Administrator);
            // 
            // panel1
            // 
            panel1.Controls.Add(buttonSubjectAssignmentForm);
            panel1.Controls.Add(buttonTeacherForm);
            panel1.Controls.Add(buttonSalaryForm);
            panel1.Controls.Add(buttonSubjectForm);
            panel1.Location = new Point(5, 795);
            panel1.Name = "panel1";
            panel1.Size = new Size(1629, 110);
            panel1.TabIndex = 12;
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
            // FormSubject
            // 
            buttonSubjectForm.Click += OpenSubjectForm;
            buttonSalaryForm.Click += OpenSalaryForm;
            buttonTeacherForm.Click += OpenTeacherAdminStudentForm;
            buttonSubjectAssignmentForm.Click += OpenSubjectAssignmentForm;


            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1630, 913);
            Controls.Add(panel1);
            Controls.Add(dataGridViewSubject);
            Controls.Add(buttonSubmit);
            Controls.Add(richTextBoxDescription);
            Controls.Add(labelDescription);
            Controls.Add(textBoxCode);
            Controls.Add(labelCode);
            Controls.Add(textBoxName);
            Controls.Add(labelName);
            Controls.Add(label1);
            Name = "FormSubject";
            Text = "FormSubject";
            ((System.ComponentModel.ISupportInitialize)dataGridViewSubject).EndInit();
            ((System.ComponentModel.ISupportInitialize)subjectBindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)subjectBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)administratorBindingSource).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label labelName;
        private TextBox textBoxName;
        private Label labelCode;
        private TextBox textBoxCode;
        private Label labelDescription;
        private RichTextBox richTextBoxDescription;
        private Button buttonSubmit;
        private DataGridView dataGridViewSubject;
        private BindingSource subjectBindingSource1;
        private BindingSource subjectBindingSource;
        private BindingSource administratorBindingSource;
        private DataGridViewTextBoxColumn positionDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Code;
        private Panel panel1;
        private Button buttonSubjectAssignmentForm;
        private Button buttonTeacherForm;
        private Button buttonSalaryForm;
        private Button buttonSubjectForm;
    }
}