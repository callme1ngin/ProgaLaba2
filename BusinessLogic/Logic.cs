using Model;
using System;
using System.IO;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Threading;

namespace BusinessLogic
{
    public class Logic
    {
        private StudentService service;
        private FileSystemWatcher watcher;

        public Logic(StudentService service, string flagFilePath, Action reloadAction)
        {
            this.service = service;
            var folderPath = Path.GetDirectoryName(flagFilePath);
            var fileName = Path.GetFileName(flagFilePath);
            watcher = new FileSystemWatcher(folderPath, fileName)
            {
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName,
                EnableRaisingEvents = true
            };
            watcher.Changed += (s, e) => reloadAction?.Invoke();
        }

        public void AddStudent(string name, string speciality, string group)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(speciality) || string.IsNullOrWhiteSpace(group))
                return;
            var student = new Student { Name = name, Speciality = speciality, Group = group };
            service.AddStudent(student);
        }

        public void DeleteStudent(int id)
        {
            service.RemoveStudent(id);
        }

        public Student GetById(int id)
        {
            return service.GetStudent(id);
        }

        public List<(string, string, string, int)> GetList()
            => service.GetAllStudents().Select(x => (x.Name, x.Group, x.Speciality, x.Id)).ToList();

        public Dictionary<string, int> GetGistogram()
            => service.GetAllStudents().GroupBy(s => s.Speciality).ToDictionary(g => g.Key, g => g.Count());
    }
}
