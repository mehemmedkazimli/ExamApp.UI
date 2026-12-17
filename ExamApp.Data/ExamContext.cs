using System.Data.Entity;
using System.Runtime.Remoting.Contexts;

namespace ExamApp.Data
{
    public class ExamContext : DbContext
    {
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<ExamResult> ExamResults { get; set; }
    }
}