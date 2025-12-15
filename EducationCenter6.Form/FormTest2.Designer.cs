using EducationCenter6.Common.Enums;

namespace EducationCenter6.FormApp
{
    partial class FormTest2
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
            labelFormTest = new Label();
            labelName = new Label();
            textBoxFullName = new TextBox();
            labelDoB = new Label();
            dateTimePicker1 = new DateTimePicker();
            labelRole = new Label();
            comboBoxRole = new ComboBox();
            SuspendLayout();
            // 
            // labelFormTest
            // 
            labelFormTest.AutoSize = true;
            labelFormTest.Location = new Point(536, 30);
            labelFormTest.Name = "labelFormTest";
            labelFormTest.Size = new Size(85, 25);
            labelFormTest.TabIndex = 0;
            labelFormTest.Text = "Tên Form";
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(61, 73);
            labelName.Name = "labelName";
            labelName.Size = new Size(91, 25);
            labelName.TabIndex = 1;
            labelName.Text = "Full Name";
            // 
            // textBoxFullName
            // 
            textBoxFullName.Location = new Point(224, 70);
            textBoxFullName.Name = "textBoxFullName";
            textBoxFullName.Size = new Size(422, 31);
            textBoxFullName.TabIndex = 2;
            // 
            // labelDoB
            // 
            labelDoB.AutoSize = true;
            labelDoB.Location = new Point(61, 126);
            labelDoB.Name = "labelDoB";
            labelDoB.Size = new Size(112, 25);
            labelDoB.TabIndex = 3;
            labelDoB.Text = "Date of Birth";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(225, 127);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(421, 31);
            dateTimePicker1.TabIndex = 4;
            // 
            // labelRole
            // 
            labelRole.AutoSize = true;
            labelRole.Location = new Point(61, 189);
            labelRole.Name = "labelRole";
            labelRole.Size = new Size(46, 25);
            labelRole.TabIndex = 5;
            labelRole.Text = "Role";
            // 
            // comboBoxRole
            // 
            comboBoxRole.FormattingEnabled = true;
            comboBoxRole.Location = new Point(225, 186);
            comboBoxRole.Name = "comboBoxRole";
            comboBoxRole.Size = new Size(421, 33);
            comboBoxRole.TabIndex = 6;
            // 
            // FormTest2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1140, 450);
            Controls.Add(comboBoxRole);
            Controls.Add(labelRole);
            Controls.Add(dateTimePicker1);
            Controls.Add(labelDoB);
            Controls.Add(textBoxFullName);
            Controls.Add(labelName);
            Controls.Add(labelFormTest);
            Name = "FormTest2";
            Text = "FormTest2";
            ResumeLayout(false);
            PerformLayout();
        }

        private void InitializeComboBox()
        {
            comboBoxRole.DataSource = Enum.GetValues(typeof(RoleEnum));
        }
        #endregion

        private Label labelFormTest;
        private Label labelName;
        private TextBox textBoxFullName;
        private Label labelDoB;
        private DateTimePicker dateTimePicker1;
        private Label labelRole;
        private ComboBox comboBoxRole;
    }
}