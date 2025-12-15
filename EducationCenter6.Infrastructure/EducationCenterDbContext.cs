using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EducationCenter6.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;

namespace EducationCenter6.Infrastructure
{
    public class EducationCenterDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // See https://github.com/aspnet/EntityFramework/issues/639
            //var connectionString = "Server=.\\MSSQLSERVER, 1433;Database=EducationCenterDatabase;User ID=sa; Password=P@ssword12345; TrustServerCertificate=True; Trusted_Connection=False; MultipleActiveResultSets=true;";
            var connectionString = "Server=.;Database=EducationCenterDatabase;User ID=sa; Password=matkhaudenho; TrustServerCertificate=True; Trusted_Connection=False; MultipleActiveResultSets=true;";
            optionsBuilder.UseSqlServer(connectionString);
        }

        /// <summary>--
        /// Configure constraints for Entities. Includes:
        ///     + Composite Primary Keys
        ///     + MaxLength của String
        /// </summary>
        /// <param name="modelBuilder"></param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AdministratorSalaryDetail>()
                .HasKey(c => new { c.AdministratorId, c.SalaryId });

            modelBuilder.Entity<StudentSubjectDetail>()
                .HasKey(c => new { c.StudentId, c.SubjectId });

            modelBuilder.Entity<TeacherSalaryDetail>()
                .HasKey(c => new { c.TeacherId, c.SalaryId });

            modelBuilder.Entity<TeacherSubjectDetail>()
                .HasKey(c => new { c.TeacherId, c.SubjectId });
        }

        //=== Step 2: DbSet
        public DbSet<Administrator> Administrators { get; set; }
        public DbSet<AdministratorSalaryDetail> AdministratorSalaryDetails { get; set; }
        public DbSet<Salary> Salaries { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentSubjectDetail> StudentSubjectDetails { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<TeacherSalaryDetail> TeacherSalaryDetails { get; set; }
        public DbSet<TeacherSubjectDetail> TeacherSubjectDetails { get; set; }
        //=== Step 3: Add-Migration (Microsoft.EntityFrameworkCore.Tools)
        //Open Package Manager Console and run code add-migration + [Name] then update-database 
    }
}
