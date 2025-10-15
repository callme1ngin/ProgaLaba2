using BusinessLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ProgaConsole
{
    internal class Program
    {
        

        static void Main(string[] args)
        {
            Logic logic = new Logic();

            void Redraw()
            {
                Console.Clear();
                Console.WriteLine("Управление студентами");
                Console.WriteLine("Добавить - 1 | Удалить - 2 | Список - 3 | Выход - 9\n");
            }


            logic.SetOnReload(Redraw);
            Redraw();

            int button = 0;

            while (button != 9)
            {
                button = Convert.ToInt32(Console.ReadLine());

                switch (button)
                {
                    case 1:
                        Console.WriteLine("\nВведите ФИО\n");
                        string name = Console.ReadLine();
                        Console.WriteLine("\nВведите специальность\n");
                        string speciality = Console.ReadLine();
                        Console.WriteLine("\nВведите группу\n");
                        string group = Console.ReadLine();
                        logic.AddStudent(name, speciality, group);
                        Redraw();
                        break;

                    case 2:
                        foreach (var student in logic.GetList())
                        {
                            Console.WriteLine($"\nИмя: {student.Item1}\tСпециальность: {student.Item2}\tГруппа: {student.Item3}\tID: {student.Item4}\n");
                        }
                        if (logic.GetList().Count != 0)
                        {
                            Console.WriteLine("\nВведите Id\n");
                            int id = Convert.ToInt32(Console.ReadLine());
                            logic.DeleteStudent(id);
                            Redraw();
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Нет студентов для удаления. Нажмите любую клавишу чтобы продолжить.");
                            Console.ReadKey();
                            Redraw();
                            break;
                        }
                    case 3:
                        if (logic.GetList().Count != 0)
                        {
                            foreach (var student in logic.GetList())
                            {
                                Console.WriteLine($"\nИмя: {student.Item1}\tСпециальность: {student.Item2}\tГруппа: {student.Item3}\tID: {student.Item4}\n");
                            }
                            Console.WriteLine("Нажмите любую клавишу для продолжения");
                            Console.ReadKey();
                            Redraw();
                            break;
                        }
                        else
                        {
                            Console.WriteLine("В списке нет студентов. Нажмите любую клавишу чтобы продолжить.");
                            Console.ReadKey();
                            Redraw();
                            break;
                        }

                        
                }
            }
        }
    }
}