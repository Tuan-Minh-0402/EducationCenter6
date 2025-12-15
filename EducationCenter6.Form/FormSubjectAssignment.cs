using EducationCenter6.Common.Enums;
using EducationCenter6.Common.Objects;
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
    public partial class FormSubjectAssignment : Form
    {
        private readonly EducationCenterDbContext _context;
        private RoleEnum _role = RoleEnum.Teacher;

        public FormSubjectAssignment(EducationCenterDbContext context)
        {
            _context = context;

            InitializeComponent();
            //InitializeCheckedBoxList();
            InitializeCheckedBoxList_V2();
            OnCheckChanged();
            InitializeSubjects();

        }
            
        /// <summary>
        /// Add Subject to Teacher and Student Form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonAssign_Click(object sender, EventArgs e)
        {
            try
            {
                var listSelectedItems = checkedListBoxPeople.CheckedItems;
                if (listSelectedItems != null && listSelectedItems.Count > 0)
                {
                    foreach (var itemChecked in listSelectedItems)
                    {
                        if (itemChecked == null) continue;
                        //=== Cast data to BaseObject type (Type casted for DataGridView in DataSource section)
                        var person = itemChecked as BaseObject;
                        if (person == null) continue;
                        var idPerson = person.Value;
                        var subject1 = comboBoxSubject1.SelectedValue as BaseObject;
                        var idSubject1 = 0;
                        if (subject1 != null)
                        {
                            idSubject1 = subject1.Value;
                        }
                        var subject2 = comboBoxSubject2.SelectedValue as BaseObject;
                        var idSubject2 = subject2?.Value;
                        switch (_role)
                        {
                            case RoleEnum.Teacher:
                                CreateTeacherSubjectDetails(idPerson, idSubject1, idSubject2.Value);
                                break;
                            case RoleEnum.Student:
                                CreateStudentSubjectDetails(idPerson, idSubject1, idSubject2.Value);
                                break;
                        }
                    }
                }
                
                _context.SaveChanges();

            }
            catch (Exception ex)
            {
            }

        }

        private bool CreateTeacherSubjectDetails(int idTeacher, int idSubject1, int idSubject2)
        {
            bool isOK = false;
            try
            {
                //=== Check for existance of TeacherId and StudentId columns ===//
                var teacherSubject1 = _context.TeacherSubjectDetails
                    .Where(tsd => tsd.TeacherId == idTeacher && tsd.SubjectId == idSubject1)
                    .SingleOrDefault();
                //=== Add to Database if not exist ===//
                if (teacherSubject1 == null)
                {
                    var newTeacherSubject = new TeacherSubjectDetail
                    {
                        TeacherId = idTeacher,
                        SubjectId = idSubject1,
                        Position = 1,
                    };
                    _context.TeacherSubjectDetails.Add(newTeacherSubject);
                }

                var teacherSubject2 = _context.TeacherSubjectDetails
                    .Where(tsd => tsd.TeacherId.Equals(idTeacher) && tsd.SubjectId.Equals(idSubject2))
                    .SingleOrDefault();
                //=== Add to Database if not exist ===//
                if (teacherSubject2 == null)
                {
                    var newTeacherSubject2 = new TeacherSubjectDetail
                    {
                        TeacherId = idTeacher,
                        SubjectId = idSubject2,
                        Position = 2,
                    };
                    _context.TeacherSubjectDetails.Add(newTeacherSubject2);
                }
                isOK = true;
            }
            catch
            {

            }

            return isOK;
        }

        private bool CreateStudentSubjectDetails(int idStudent, int idSubject1, int idSubject2)
        {
            bool isOK = false;
            try
            {
                var studentSubject1 = _context.StudentSubjectDetails
                                        .Where(tsd => tsd.StudentId.Equals(idStudent) && tsd.SubjectId == idSubject1)
                                        .SingleOrDefault();
                //=== Add to Database if not exist ===//
                if (studentSubject1 == null)
                {
                    var newStudentSubject = new StudentSubjectDetail
                    {
                        StudentId = idStudent,
                        SubjectId = idSubject1,
                        Position = 1,
                    };
                    _context.StudentSubjectDetails.Add(newStudentSubject);
                }

                var studentSubject2 = _context.StudentSubjectDetails
                    .Where(tsd => tsd.StudentId == idStudent && tsd.SubjectId == idSubject2)
                    .SingleOrDefault();
                //=== Add to Database if not exist ===//
                if (studentSubject2 == null)
                {
                    var newStudentSubject2 = new StudentSubjectDetail
                    {
                        StudentId = idStudent,
                        SubjectId = idSubject2,
                        Position = 2,
                    };
                    _context.StudentSubjectDetails.Add(newStudentSubject2);
                }
                isOK = true;
            }
            catch
            {
            }

            return isOK;
        }

        private void buttonPersonForm_Click(object sender, EventArgs e)
        {
            //=== THIS is currently  FormSubjectAssignment ==//
            this.Hide();
            if(Program.formTeacher == null)
            {
                Program.formTeacher = new FormTeacher(_context);

            }

            Program.formTeacher.Location = this.Location;
            Program.formTeacher.StartPosition = FormStartPosition.Manual;
            Program.formTeacher.FormClosing += delegate {
                //=== If Form SubjectAssignment is closed then open Form Teacher ===//
                this.Show();
            };
            Program.formTeacher.Show();
        }


        private void OpenSubjectForm(object sender, EventArgs e)
        {
            //=== THIS is currently  Form SubjectAssignment ==//
            this.Hide();
            if (Program.formSubject == null)
            {
                Program.formSubject = new FormSubject(_context);
            }

            Program.formSubject.Location = this.Location;
            Program.formSubject.StartPosition = FormStartPosition.Manual;
            Program.formSubject.FormClosing += delegate
            {
                //=== If Form SubjectAssignment is closed then open Form Subject ===//
                Program.formSalary.Close();
                Program.formTeacher.Close();
                Program.formSubjectAssignment.Close();
            };
            Program.formSubject.Show();
            //this.Close();

        }

        private void OpenTeacherAdminStudentForm(object sender, EventArgs e)
        {
            //=== THIS is currently  Form SubjectAssignment ==//
            this.Hide();
            if (Program.formTeacher == null)
            {
                Program.formTeacher = new FormTeacher(_context);
            }
            Program.formTeacher.Location = this.Location;
            Program.formTeacher.StartPosition = FormStartPosition.Manual;
            Program.formTeacher.FormClosing += delegate
            {
                //=== If Form SubjectAssignment is closed then open Form Teacher ===//
                Program.formSalary.Close();
                Program.formSubject.Close();
                Program.formSubjectAssignment.Close();
            };
            Program.formTeacher.Show();
            //this.Close();

        }

        private void OpenSubjectAssignmentForm(object sender, EventArgs e)
        {
            //=== THIS is currently Form SubjectAssignment ===//
            this.Hide();
            if (Program.formSubjectAssignment == null)
            {
                Program.formSubjectAssignment = new FormSubjectAssignment(_context);
            }
            Program.formSubjectAssignment.Location = this.Location;
            Program.formSubjectAssignment.StartPosition = FormStartPosition.Manual;
            Program.formSubjectAssignment.FormClosing += delegate
            {
                //=== Reopen Form SubjectAssignment ===//
                Program.formSalary.Close();
                Program.formSubject.Close();
                Program.formTeacher.Close();
            };
            Program.formSubjectAssignment.Show();
        }

        private void OpenSalaryForm(object sender, EventArgs e)
        {
            //=== THIS is currently Form SubjectAssignment ===//
            this.Hide();
            if (Program.formSalary == null)
            {
                Program.formSalary = new FormSalary(_context);
            }
            Program.formSalary.Location = this.Location;
            Program.formSalary.StartPosition = FormStartPosition.Manual;
            Program.formSalary.FormClosing += delegate
            {
                //=== If Form SubjectAssignment is closed then open Form Salary ===//
                Program.formSubjectAssignment.Close();
                Program.formSubject.Close();
                Program.formTeacher.Close();
            };
            Program.formSalary.Show();
        }
    }
}
