using DataAccess;
using Model;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class UpdateFlagHelper
    {
        public static void Touch(string flagFilePath)
        {
            File.WriteAllText(flagFilePath, DateTime.Now.ToString());
        }
    }

    public class StudentService
    {
        private readonly IStudentRepository repository;
        private readonly string flagFilePath;

        // flagFilePath — путь к файлу "updated.flag" для FileSystemWatcher
        public StudentService(IStudentRepository repo, string flagFilePath = @"C:\ProgaLabs\updated.flag")
        {
            repository = repo;
            this.flagFilePath = flagFilePath;
        }

        public void AddStudent(Student student)
        {
            repository.Create(student);
            UpdateFlagHelper.Touch(flagFilePath); // Обновляем флаг-файл после добавления
        }

        public List<Student> GetAllStudents()
        {
            return repository.ReadAll();
        }

        public Student GetStudent(int id)
        {
            return repository.ReadById(id);
        }

        public void RemoveStudent(int id)
        {
            repository.Delete(id);
            UpdateFlagHelper.Touch(flagFilePath); // Обновляем флаг-файл после удаления
        }
    }


}
