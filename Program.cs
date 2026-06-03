using System;
using System.Security.Cryptography;
using System.Xml.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace practicalDemo
{
    public class Employee
    {
        public int id;
        public string name;
        public string email;
        public double salary;


        public Employee()
        {
            id = 206;
            name = "Pulkit";
            email = "pulkitkalra271202@gmail.com";
            salary = 30000;
        }
        ~Employee() { }

        public virtual void Display()
        {
            Console.WriteLine("      Employee Details      ");
            foreach (var emp in Program.empList)
            {
                Console.WriteLine("\nEmployee ID : " + emp.id);
                Console.WriteLine("Employee Name : " + emp.name);
                Console.WriteLine("Employee Email : " + emp.email);
                Console.WriteLine("Employee Salary : " + emp.salary);
            }
        }

        public virtual void Add()
        {
            Employee emp = new Employee();

            Console.WriteLine("Employee ID : ");
            emp.id = int.Parse(Console.ReadLine());
            Console.WriteLine("Employee Name : ");
            emp.name = Console.ReadLine();
            Console.WriteLine("Employee Email : ");
            emp.email = Console.ReadLine();
            Console.WriteLine("Employee Salary : ");
            emp.salary = double.Parse(Console.ReadLine());
            Program.empList.Add(emp);
        }
        public Employee Update()
        {
            Employee UpdateEmp = GetEmployeeByID();
            Console.WriteLine("What do you want to Update: ");
            string update = Console.ReadLine();
            if (update == "id" || update == "ID")
            {
                Console.WriteLine("Employee ID : ");
                id = int.Parse(Console.ReadLine());
                UpdateEmp.id = id;
            }
            else if (update == "name" || update == "Name")
            {
                Console.WriteLine("Employee Name : ");
                string name = Console.ReadLine();
                UpdateEmp.name = name;
            }
            else if (update == "email" || update == "Email")
            {
                Console.WriteLine("Employee Email : ");
                string email = Console.ReadLine();
                UpdateEmp.email = email;
            }
            else if (update == "salary" || update == "Salary")
            {
                Console.WriteLine("Employee Salary : ");
                double salary = double.Parse(Console.ReadLine());
                UpdateEmp.salary = salary;
            }
            else
            {
                Console.WriteLine("Invalid Input");
            }

            return null;
        }

        public void Delete()
        {
            Employee DeleteEmp = GetEmployeeByID();
            Console.WriteLine("Do you want to Delete it? ");
            string delete = Console.ReadLine();
            if (delete == "yes" || delete == "Yes")
            {
                Program.empList.Remove(DeleteEmp);
                Console.WriteLine("Employee Deleted");
            }
            else
            {
                Console.WriteLine("Okay, exisiting");
            }
        }
        public Employee GetEmployeeByID()
        {
            Console.WriteLine("Employee ID : ");
            int id = int.Parse(Console.ReadLine());
            foreach (var emp in Program.empList)
            {
                if (id == emp.id)
                {
                    Console.WriteLine("Employee ID : " + emp.id);
                    Console.WriteLine("Employee Name : " + emp.name);
                    Console.WriteLine("Employee Email : " + emp.email);
                    Console.WriteLine("Employee Salary : " + emp.salary);
                    return emp;
                    break;
                }

                else
                {
                    Console.WriteLine("Employee not found");
                }
            }
            return null;
        }
    }
    public sealed class Manager : Employee
    {
        double bonus;
        public override void Add()
        {
            Manager m1 = new Manager();

            Console.WriteLine("Manager ID : ");
            m1.id = int.Parse(Console.ReadLine());
            Console.WriteLine("Manager Name : ");
            m1.name = Console.ReadLine();
            Console.WriteLine("Manager Email : ");
            m1.email = Console.ReadLine();
            Console.WriteLine("Manager Salary : ");
            m1.salary = double.Parse(Console.ReadLine());
            Console.WriteLine("Manager Bonus : ");
            m1.bonus = double.Parse(Console.ReadLine());
            Program.mList.Add(m1);
        }
        public override void Display()
        {
            Console.WriteLine("      Manager Details      ");
            foreach (var m1 in Program.mList)
            {
                Console.WriteLine("\nManager ID : " + m1.id);
                Console.WriteLine("Manager Name : " + m1.name);
                Console.WriteLine("Manager Email : " + m1.email);
                Console.WriteLine("Manager Salary : " + m1.salary);
            }
        }

    }
    public class Program
    {
        public static List<Employee> empList = new List<Employee>();
        public static List<Manager> mList = new List<Manager>();

        static void Main(string[] args)
        {
            
            Employee emp = new Employee();
            empList.Add(emp);
            Manager m1 = new Manager();
            bool Continue = true;
            while (Continue == true)
            {
                Console.WriteLine("\n      Main Menu      ");
                Console.WriteLine("1. Employee Details.");
                Console.WriteLine("2. Manager Details.");
                Console.WriteLine("3. Add Employee Details.");
                Console.WriteLine("4. Add Manager Details.");
                Console.WriteLine("5. Update Employee Details.");
                Console.WriteLine("6. Delete Employee Details.");
                Console.WriteLine("7. Get Employee Details by ID.");
                Console.WriteLine("8. Exit.");
                int menu;
                Console.WriteLine("Choose Options from 1 to 8 : ");
                menu = int.Parse(Console.ReadLine());
                switch (menu)
                {
                    case 1:
                        emp.Display();
                        break;
                    case 2:
                        m1.Display();
                        break;
                    case 3:
                        emp.Add();
                        break;
                    case 4:
                        m1.Add();
                        break;
                    case 5:
                        emp.Update();
                        break;
                    case 6:
                        emp.Delete();
                        break;
                    case 7:
                        emp.GetEmployeeByID();
                        break;
                    case 8:
                        Continue = false;
                        Console.WriteLine("Exiting the program.");
                        break;
                    default:
                        Console.WriteLine("Invalid Input");
                        break;
                }
            }
        }
    }
}