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
        public int id = 0;
        public List<Student> students { get; set; } = new List<Student>();

        private readonly string dataDir = @"D:\ProgaLabs\ProgaLaba1\BusinessLogic\bin\Debug";
        private readonly string dataFile;
        private System.IO.FileSystemWatcher watcher;
        private Action onReload; 

        

        public Logic(string folder = null)
        {
            Directory.CreateDirectory(dataDir);
            dataFile = Path.Combine(dataDir, "students.json");

            Load();

            watcher = new FileSystemWatcher
            {
                Path = dataDir,
                Filter = Path.GetFileName(dataFile),
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName,
                EnableRaisingEvents = true
            };
            watcher.Changed += (_, __) => ReloadAndNotify();
        }

        public void SetOnReload(Action callback) => onReload = callback;

        public void AddStudent(string name, string speciality, string group)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(speciality) || string.IsNullOrWhiteSpace(group))
                return;

            students.Add(new Student { Name = name, Speciality = speciality, Group = group, Id = id });
            id++;
            Save();
        }

        public void DeleteStudent(int sid)
        {
            var st = students.FirstOrDefault(s => s.Id == sid);
            if (st != null)
            {
                students.Remove(st);
                Save();
            }
        }

        public List<(string, string, string, int)> GetList()
            => students.Select(x => (x.Name, x.Group, x.Speciality, x.Id)).ToList();

        public Dictionary<string, int> GetGistogram() 
        { 
            return students.GroupBy(s => s.Speciality).ToDictionary(g => g.Key, g => g.Count()); 
        }

        private void ReloadAndNotify()
        {
            Load();
            onReload?.Invoke();
        }

        private void Load()
        {
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    if (!File.Exists(dataFile))
                    {
                        id = 0;
                        students = new List<Student>();
                        Save(); 
                        return;
                    }
                    var json = File.ReadAllText(dataFile, Encoding.UTF8);
                    var store = JsonSerializer.Deserialize<Store>(json);
                    if (store != null)
                    {
                        id = store.nextId;
                        students = store.students ?? new List<Student>();
                    }
                }
                catch (IOException)
                {
                    System.Threading.Thread.Sleep(80); 
                }
            }
        }

        private void Save()
        {
            var store = new Store { nextId = id, students = students };
            var json = JsonSerializer.Serialize(store, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(dataFile, json, Encoding.UTF8);
        }
    }
}
