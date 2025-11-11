using Microsoft.EntityFrameworkCore;
namespace TorricoAPI.Models

{
    public class SchoolContext : DbContext
    {
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=LAB1502-007\\SQLEXPRESS;Database=Schoo2025lDb;" +
        //    "Integrated Security=true; trustservercertificate=True;");  
        //}
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public SchoolContext(DbContextOptions<SchoolContext> options)
            : base(options)
        {
        }
        
    }
}
