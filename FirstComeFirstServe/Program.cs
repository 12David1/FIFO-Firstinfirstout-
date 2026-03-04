using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstComeFirstServe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> student = new Queue<string>();
            int choice;
            do
            {
                Console.WriteLine("1.add student to queue");
                Console.WriteLine("2. see who is next");
                Console.WriteLine("3. serve next student");
                Console.WriteLine("4.exit");
                choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("enter student name");
                        string name = Console.ReadLine();
                        student.Enqueue(name);
                        break;
                    case 2:
                        if (student.Count > 0)
                        {
                            Console.WriteLine("next student is " + student.Peek());

                        }
                        else
                        {
                            Console.WriteLine("no one is next");
                        }
                        break;
                    case 3:
                        if (student.Count > 0)
                        {
                            Console.WriteLine(student.Dequeue());
                        }
                        else
                        {
                            Console.WriteLine("no student serve");
                        }
                        break;
                    case 4:
                        Console.WriteLine("exiting");
                        break;
                    default:
                        Console.WriteLine("invalid");
                        break;
                }
            } while (choice != 4);
        }
    }
}
