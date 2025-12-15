using System.ComponentModel;

namespace EducationCenter6.Infrastructure.Entities
{
    /// <summary>
    /// List of Student currently learn and Teacher currently teach Subject 
    /// </summary>
    public class Subject
    {
        public Subject()
        {
            TeacherSubjectDetails = new List<TeacherSubjectDetail>();
            StudentSubjectDetails = new List<StudentSubjectDetail>();
        }
        public int Id { get; set; }
        public string Name { get; set; }

        [Description("Description")]
        public string Description { get; set; }

        [Description("Code")]
        public string Code { get; set; }
        public int Position { get; set; }

        public virtual List<TeacherSubjectDetail> TeacherSubjectDetails { get; set; }
        public virtual List<StudentSubjectDetail> StudentSubjectDetails { get; set; }

    }
}
