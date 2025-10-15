using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public interface IStudentRepository
    {
        void Create(Student student);
        List<Student> ReadAll();
        Student ReadById(int id);
        void Delete(int id);
    }

}
