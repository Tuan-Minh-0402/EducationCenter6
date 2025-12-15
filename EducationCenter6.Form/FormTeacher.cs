using EducationCenter6.Common.Enums;
using EducationCenter6.Infrastructure;
using EducationCenter6.Infrastructure.Entities;
using System.Data;

namespace EducationCenter6.FormApp
{
    public partial class FormTeacher : Form
    {
        private readonly EducationCenterDbContext _context;
        private int idPerson;
        private Teacher _teacher = null;
        private Student _student = null;
        private Administrator _admin = null;
        private RoleEnum _role;

        public FormTeacher(EducationCenterDbContext context)
        {
            _context = context;

            _role = RoleEnum.Teacher;
            InitializeComponent();
            InitializeComboBox();
            InitializeDataGridViewByRole(_role);
            OnCheckChanged();
        }

        private void buttonSubmit_Click(object sender, EventArgs e)
        //private async Task<bool> buttonSubmit_Click(object sender, EventArgs e)
        {
            var isOK = false;
            try
            {

                var fullName = textBoxFullName.Text?.Trim();
                //if(fullName != null || fullName == "")
                if (string.IsNullOrEmpty(fullName))
                {
                    MessageBox.Show("Please enter data!");
                    return;
                }
                var dateOfBirth = datePickerDateOfBirth.Value;
                var phone = textBoxPhone.Text?.Trim();
                var email = textBoxEmail.Text?.Trim();



                
                _role = radioButtonAdmin.Checked
                                ? RoleEnum.Admin : (radioButtonTeacher.Checked
                                        ? RoleEnum.Teacher : RoleEnum.Student);
                switch (_role)
                {
                    case RoleEnum.Admin:
                        SaveAdministratorDatabase(fullName, dateOfBirth, phone, email, _role);
                        break;
                    case RoleEnum.Teacher:
                        SaveTeacherDatabase(fullName, dateOfBirth, phone, email, _role);
                        break;
                    case RoleEnum.Student:
                        SaveStudentDatabase(fullName, dateOfBirth, phone, email, _role);

                        break;
                    default:
                        break;
                }

                MessageBox.Show("Updated successfully!");
                //=== Clear Form ===//
                ResetForm();
                InitializeDataGridViewByRole(_role);
            }
            catch (Exception ex)
            {

            }
            //return isOK;
        }


        private void buttonSubmit_ClickUpdate(object sender, EventArgs e)
        //private async Task<bool> buttonSubmit_Click(object sender, EventArgs e)
        {
            var isOK = false;
            try
            {
                var fullName = textBoxFullName.Text?.Trim();
                var dateOfBirth = datePickerDateOfBirth.Value;
                var phone = textBoxPhone.Text?.Trim();
                var email = textBoxEmail.Text?.Trim();

                _role = radioButtonAdmin.Checked
                                ? RoleEnum.Admin : (radioButtonTeacher.Checked
                                        ? RoleEnum.Teacher : RoleEnum.Student);
                switch (_role)
                {
                    case RoleEnum.Admin:
                        UpdateAdministratorDatabase(fullName, dateOfBirth, phone, email, _role);
                        break;
                    case RoleEnum.Teacher:
                        UpdateTeacherDatabase(fullName, dateOfBirth, phone, email, _role);
                        break;
                    case RoleEnum.Student:
                        UpdateStudentDatabase(fullName, dateOfBirth, phone, email, _role);
                        break;
                    default:
                        break;
                }

                MessageBox.Show("Updated successfully!");
                //=== Clear Form ===//
                ResetForm();
                //=== Reload DataGridView ===//
                InitializeDataGridViewByRole(_role);

            }
            catch (Exception ex)
            {

            }
            //return isOK;
        }

        private bool ResetForm()
        {
            bool isOK = false;
            textBoxFullName.Text = "";
            datePickerDateOfBirth.Value = DateTime.Now;
            textBoxEmail.Text = "";
            textBoxPhone.Text = "";
            comboBoxRole.SelectedItem = _role;
            isOK = true;
            buttonSubmit.Click -= buttonSubmit_Click;
            buttonSubmit.Click -= buttonSubmit_ClickUpdate;
            buttonSubmit.Click += buttonSubmit_Click;

            return isOK;
        }

        private void showDataAdmin(object sender, EventArgs e)
        {
            labelForm.Text = "Admin Form";
            //comboBoxRole.SelectedValue = RoleEnum.Admin;
            comboBoxRole.SelectedItem = RoleEnum.Admin;
            _role = RoleEnum.Admin;
            //=== Set Data for Data Grid View ===//
            //var role = 
            InitializeDataGridViewByRole(RoleEnum.Admin);
        }

        private void showDataTeacher(object sender, EventArgs e)
        {
            labelForm.Text = "Teacher Form";
            comboBoxRole.SelectedItem = RoleEnum.Teacher;
            _role = RoleEnum.Teacher;

            InitializeDataGridViewByRole(RoleEnum.Teacher);
        }

        private void showDataStudent(object sender, EventArgs e)
        {
            labelForm.Text = "Student Form";
            comboBoxRole.SelectedItem = RoleEnum.Student;
            _role = RoleEnum.Student;

            InitializeDataGridViewByRole(RoleEnum.Student);
        }

        /// <summary>
        /// The function is common to all 3 ShowData functions for Admin, Teacher and Student above.
        /// </summary>
        /// <param name="sender">EventHandler default</param>
        /// <param name="e">EventHandlerv default</param>
        /// <param name="role">input role</param>
        private void ShowDataByRole(object sender, EventArgs e, RoleEnum role)
        {
            labelForm.Text = role.ToString() + " Form";
            comboBoxRole.SelectedItem = role;
            _role = role;
            InitializeDataGridViewByRole(role);
        }

        private bool SaveTeacherDatabase(string fullName, DateTime dateOfBirth,
            string phone, string email, RoleEnum role)
        {
            var isOK = false;
            //var context = new EducationCenterDbContext();
            //=== Initialize and eliminate context variables after the function block ends (IDisposable) ===//
            using (var context = new EducationCenterDbContext())
            {
                var count = context.Teachers.Count();
                var newTeacher = new Teacher
                {
                    FullName = fullName,
                    DateOfBirth = dateOfBirth,
                    Phone = phone,
                    Email = email,
                    //Role = RoleEnum.Teacher,
                    Role = role,
                    Position = count + 1,
                };
                newTeacher.Name = newTeacher.GetNameFromFullName(fullName);
                newTeacher.Age = newTeacher.GetAge(dateOfBirth);

                context.Teachers.Add(newTeacher);
                context.SaveChanges();
                //await context.SaveChangesAsync();
                isOK = true;
            }
            return isOK;
        }

        private bool UpdateTeacherDatabase(string fullName, DateTime dateOfBirth,
            string phone, string email, RoleEnum role)
        {
            var isOK = false;
            var teacher = _context.Teachers
                .Where(t => t.Id == idPerson)
                .SingleOrDefault();
            if (teacher != null)
            {
                teacher.FullName = fullName;
                teacher.DateOfBirth = dateOfBirth;
                teacher.Phone = phone;
                teacher.Email = email;
                _context.SaveChanges();
                isOK = true;
            }
            return isOK;
        }

        private bool SaveStudentDatabase(string fullName, DateTime dateOfBirth,
            string phone, string email, RoleEnum role)
        {
            var isOK = false;
            var count = _context.Students.Count();
            var newStudent = new Student
            {
                FullName = fullName,
                DateOfBirth = dateOfBirth,
                Phone = phone,
                Email = email,
                //Role = RoleEnum.Teacher,
                Role = role,
                Position = count + 1,
            };
            newStudent.Name = newStudent.GetNameFromFullName(fullName);
            newStudent.Age = newStudent.GetAge(dateOfBirth);

            _context.Students.Add(newStudent);
            _context.SaveChanges();
            //await context.SaveChangesAsync();
            isOK = true;
            return isOK;
        }

        private bool UpdateStudentDatabase(string fullName, DateTime dateOfBirth,
            string phone, string email, RoleEnum role)
        {
            var isOK = false;
            var student = _context.Students
                .Where(t => t.Id == idPerson)
                .SingleOrDefault();
            if (student != null)
            {
                student.FullName = fullName;
                student.DateOfBirth = dateOfBirth;
                student.Phone = phone;
                student.Email = email;
                _context.SaveChanges();
                isOK = true;
            }
            return isOK;
        }
        private bool SaveAdministratorDatabase(string fullName, DateTime dateOfBirth,
            string phone, string email, RoleEnum role)
        {
            var isOK = false;
            //var context = new EducationCenterDbContext();

            var count = _context.Administrators.Count();
            var newAdmin = new Administrator
            {
                FullName = fullName,
                DateOfBirth = dateOfBirth,
                Phone = phone,
                Email = email,
                //Role = RoleEnum.Teacher,
                Role = role,
                Position = count + 1,
            };
            newAdmin.Name = newAdmin.GetNameFromFullName(fullName);
            newAdmin.Age = newAdmin.GetAge(dateOfBirth);

            _context.Administrators.Add(newAdmin);
            _context.SaveChanges();
            //await context.SaveChangesAsync();
            isOK = true;
            return isOK;
        }

        private bool UpdateAdministratorDatabase(string fullName, DateTime dateOfBirth,
            string phone, string email, RoleEnum role)
        {
            var isOK = false;
            var admin = _context.Administrators
                .Where(t => t.Id == idPerson)
                .SingleOrDefault();
            if (admin != null)
            {
                admin.FullName = fullName;
                if (admin.DateOfBirth != dateOfBirth)
                {
                    admin.DateOfBirth = dateOfBirth;
                    admin.Age = admin.GetAge(dateOfBirth);
                }
                admin.Phone = phone;
                admin.Email = email;
                _context.SaveChanges();
                isOK = true;
            }
            return isOK;
        }
        /// <summary>
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void gridViewEditButton_CellClick(Object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                var senderGrid = (DataGridView)sender;

                if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn &&
                    e.RowIndex >= 0)
                {
                    //=== Step 1: Grab the Id of the clicked row  ===//
                    var rowIndex = e.RowIndex;
                    int collumId = 0;
                    var columnValue = dataGridViewList[collumId, rowIndex].Value;
                    //=== Teacher Id ===//
                    var id = (int)columnValue;
                    idPerson = id;

                    //=== Step 2: Retrieve data by Id from the database ===//

                    switch (_role)
                    {
                        case RoleEnum.Admin:
                            _admin = _context.Administrators
                                        .Where(t => t.Id == idPerson)
                                        .SingleOrDefault();
                            //=== Step 3: Set value for Form ===//
                            if (_admin != null)
                            {
                                textBoxFullName.Text = _admin.FullName;
                                datePickerDateOfBirth.Value = _admin.DateOfBirth;
                                comboBoxRole.SelectedItem = _admin.Role;
                                textBoxEmail.Text = _admin.Email;
                                textBoxPhone.Text = _admin.Phone;
                                //comboBoxRole.SelectedValue = _admin.Role;
                                //comboBoxSalary.SelectedValue = teacher.SalaryId;
                            }

                            break;
                        case RoleEnum.Teacher:
                            _teacher = _context.Teachers
                                        .Where(t => t.Id == idPerson)
                                        .SingleOrDefault();
                            if (_teacher != null)
                            {
                                textBoxFullName.Text = _teacher.FullName;
                                datePickerDateOfBirth.Value = _teacher.DateOfBirth;
                                textBoxEmail.Text = _teacher.Email;
                                textBoxPhone.Text = _teacher.Phone;
                                //comboBoxRole.SelectedValue = _teacher.Role;
                                //comboBoxRole.ValueMember = _teacher.Role.ToString();
                                comboBoxRole.SelectedItem = _teacher.Role;
                                //comboBoxSalary.SelectedValue = _teacher.SalaryId;
                            }

                            break;
                        case RoleEnum.Student:
                            _student = _context.Students
                                        .Where(t => t.Id == idPerson)
                                        .SingleOrDefault();
                            if (_student != null)
                            {
                                textBoxFullName.Text = _student.FullName;
                                datePickerDateOfBirth.Value = _student.DateOfBirth;
                                comboBoxRole.SelectedItem = _student.Role;
                                textBoxEmail.Text = _student.Email;
                                textBoxPhone.Text = _student.Phone;
                            }

                            break;
                        default:
                            break;
                    }

                    //=== Step 4: Set event for Submit Button ===//
                    buttonSubmit.Click -= buttonSubmit_Click;
                    buttonSubmit.Click -= buttonSubmit_ClickUpdate;
                    buttonSubmit.Click += buttonSubmit_ClickUpdate;
                }
            }
            catch
            {

            }

        }

        /// <summary>
        /// Change to other forms
        /// </summary>
        /// <param name="sender">the object owner which calls this event</param>
        /// <param name="e"></param>
        private void buttonSubjectDetails_Click(object sender, EventArgs e)
        {
            //=== THIS is currently  FormTeacher ==//
            this.Hide();
            if (Program.formSubjectAssignment == null)
            {
                Program.formSubjectAssignment = new FormSubjectAssignment(_context);
            }

            Program.formSubjectAssignment.Location = this.Location;
            Program.formSubjectAssignment.StartPosition = FormStartPosition.Manual;
            Program.formSubjectAssignment.FormClosing += delegate
            {
                //=== If Form Teacher is closed then open Form SubjectAssignment ===//
                this.Show();
            };
            Program.formSubjectAssignment.Show();

        }


        private void OpenSubjectForm(object sender, EventArgs e)
        {
            //=== THIS is currently  FormTeacher ==//
            this.Hide();
            if (Program.formSubject == null)
            {
                Program.formSubject = new FormSubject(_context);
            }

            Program.formSubject.Location = this.Location;
            Program.formSubject.StartPosition = FormStartPosition.Manual;
            Program.formSubject.FormClosing += delegate
            {
                //=== If Form Teacher is closed then open Form Subject ===//
                Program.formSalary.Close();
                Program.formTeacher.Close();
                Program.formSubjectAssignment.Close();
            };
            Program.formSubject.Show();
            //this.Close();

        }

        private void OpenTeacherAdminStudentForm(object sender, EventArgs e)
        {
            //=== THIS is currently  FormTeacher ==//
            this.Hide();
            if (Program.formTeacher == null)
            {
                Program.formTeacher = new FormTeacher(_context);
            }
            Program.formTeacher.Location = this.Location;
            Program.formTeacher.StartPosition = FormStartPosition.Manual;
            Program.formTeacher.FormClosing += delegate
            {
                //=== Reopen Form Teacher ===//
                Program.formSalary.Close();
                Program.formSubject.Close();
                Program.formSubjectAssignment.Close();
            };
            Program.formTeacher.Show();
            //this.Close();

        }

        private void OpenSubjectAssignmentForm(object sender, EventArgs e)
        {
            //=== THIS is currently  FormTeacher ==//
            this.Hide();
            if (Program.formSubjectAssignment == null)
            {
                Program.formSubjectAssignment = new FormSubjectAssignment(_context);
            }
            Program.formSubjectAssignment.Location = this.Location;
            Program.formSubjectAssignment.StartPosition = FormStartPosition.Manual;
            Program.formSubjectAssignment.FormClosing += delegate
            {
                //=== If Form Teacher is closed then open Form SubjectAssignment ===//
                Program.formSalary.Close();
                Program.formSubject.Close();
                Program.formTeacher.Close();
            };
            Program.formSubjectAssignment.Show();
        }

        private void OpenSalaryForm(object sender, EventArgs e)
        {
            //=== THIS is currently  FormTeacher ==//
            this.Hide();
            if (Program.formSalary == null)
            {
                Program.formSalary = new FormSalary(_context);
            }
            Program.formSalary.Location = this.Location;
            Program.formSalary.StartPosition = FormStartPosition.Manual;
            Program.formSalary.FormClosing += delegate
            {
                //=== If Form Teacher is closed then open Form Salary ===//
                Program.formSubjectAssignment.Close();
                Program.formSubject.Close();
                Program.formTeacher.Close();
            };
            Program.formSalary.Show();
        }
    }
}
