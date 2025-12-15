using EducationCenter6.Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationCenter6.Infrastructure.Entities
{
    /// <summary>
    /// Manage Salary Level. VD:
    ///     + Level 1 is 100.000vnđ, 
    ///     + Level 2 is 200.000đvnđ.
    /// </summary>
    public class Salary
    {
        public Salary()
        {
            //
            TeacherSalaryDetails = new List<TeacherSalaryDetail>();
            AdministratorSalaryDetails = new List<AdministratorSalaryDetail>();
        }
        public int Id { get; set; }

        [Description("Level")]
        public int Level { get; set; }

        [Description("Coeficiency")]
        public float Coefficient { get; set; }

        [Description("Unit Salary")]
        public double UnitSalary { get; set; }

        public JobTypeEnum Type { get; set; }

        public int Position { get; set; }

        public List<TeacherSalaryDetail> TeacherSalaryDetails { get; set; }
        public virtual List<AdministratorSalaryDetail> AdministratorSalaryDetails { get; set; }
    }
}
