using EducationCenter6.Common.Enums;
using EducationCenter6.Common.Objects;
using System.Collections.ObjectModel;

namespace EducationCenter6.Infrastructure.Entities
{
    public class Administrator : Person
    {
        public Administrator()
        {
            AdministratorSalaryDetails = new Collection<AdministratorSalaryDetail>();
        }
        //public int Id { get; set; }
        //public string Name { get; set; }
        //public string Phone { get; set; }
        //public string Email { get; set; }
        //public RoleEnum Role { get; set; }

        public JobTypeEnum JobType { get; set; }
        public int WorkingHours { get; set; }

        public virtual ICollection<AdministratorSalaryDetail> AdministratorSalaryDetails { get; set; }

    }
}
