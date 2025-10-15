using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace DataAccess
{

    public class StudentDbContext : DbContext
    {
        public StudentDbContext() : base("name=StudentDbConnection") { }
        public DbSet<Student> Students { get; set; }
    }

    public class EfStudentRepository : IStudentRepository
    {
        public void Create(Student student)
        {
            using (var context = new StudentDbContext())
            {
                context.Students.Add(student);
                context.SaveChanges();
            }
        }

        public List<Student> ReadAll()
        {
            using (var context = new StudentDbContext())
                return context.Students.ToList();
        }

        public Student ReadById(int id)
        {
            using (var context = new StudentDbContext())
                return context.Students.Find(id);
        }

        public void Delete(int id)
        {
            using (var context = new StudentDbContext())
            {
                var target = context.Students.Find(id);
                if (target != null)
                {
                    context.Students.Remove(target);
                    context.SaveChanges();
                }
            }
        }
    }

}
