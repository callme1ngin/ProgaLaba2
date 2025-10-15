using BusinessLogic;
using DataAccess;
using System;
using System.Threading;

namespace ProgaConsole
{
    internal class Program
    {
        static Logic logic;
        static AutoResetEvent updateEvent = new AutoResetEvent(false);

        static void Main(string[] args)
        {
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\ProgaLabs\ProgaLaba2\DataAccess\StudentsDB.mdf;Integrated Security=True";
            var repo = new DapperStudentRepository(connectionString); 
            var repo1 = new EfStudentRepository(); 

            var service = new StudentService(repo1, @"C:\ProgaLabs\updated.flag");
            logic = new Logic(service, @"C:\ProgaLabs\updated.flag", Redraw);

            Redraw();
            int button = 0;
            while (button != 9)
            {
                button = Convert.ToInt32(Console.ReadLine());
                switch (button)
                {
                    case 1:
                        Console.WriteLine("\nВведите ФИО:");
                        var name = Console.ReadLine();
                        Console.WriteLine("Введите специальность:");
                        var speciality = Console.ReadLine();
                        Console.WriteLine("Введите группу:");
                        var group = Console.ReadLine();
                        logic.AddStudent(name, speciality, group);
                        break;
                    case 2:
                        Console.WriteLine("\nВведите Id:");
                        int id = Convert.ToInt32(Console.ReadLine());
                            logic.DeleteStudent(id);
                        break;
                    case 3:
                        ShowGistogram();
                        break;
                    case 4:
                        ShowStudentById();
                        break;
                }
            }
        }

        static void Redraw()
        {
            Console.Clear();
            ShowStudents();
            Console.WriteLine("Управление студентами");
            Console.WriteLine("Добавить - 1 | Удалить - 2 | Гистограмма - 3 | Найти по Id - 4 | Выход - 9\n");
        }

        static void ShowStudents()
        {
            var all = logic.GetList();
            if (all.Count == 0) Console.WriteLine("Список студентов пуст!\n");
            else
                foreach (var (name, group, spec, id) in all)
                    Console.WriteLine($"Имя: {name}\tСпециальность: {group}\tГруппа: {spec}\tID: {id}");
            Console.WriteLine();
        }

        static void ShowGistogram()
        {
            var gist = logic.GetGistogram();
            Console.WriteLine("\nГистограмма по специальности:");
            foreach (var pair in gist)
                Console.WriteLine($"{pair.Key} — {pair.Value}");
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
            Redraw();
        }

        static void ShowStudentById()
        {
            Console.WriteLine("\nВведите Id студента:");
            int id = Convert.ToInt32(Console.ReadLine());
            var student = logic.GetById(id);
            if (student != null)
                Console.WriteLine($"\nИД: {student.Id}\nИмя: {student.Name}\nСпециальность: {student.Speciality}\nГруппа: {student.Group}\n");
            else
                Console.WriteLine("\nСтудент с таким Id не найден!");
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
            Redraw();
        }

    }
}
