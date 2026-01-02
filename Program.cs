using System;

namespace StudentConsoleApp
{
    //we used enum to make the user select the grade
    enum Grade
    {
        Bad,
        Good,
        VeryGood,
        Excellent
    }

    //student modele
    class Student
    {
        public int Id;
        public string Name;
        public double Exam1;
        public double Exam2;
        public double Result;
        public Grade Grade;
    }

    class Node
    {
        public Student Data;
        public Node Next;
        public Node Prev;

        public Node(Student student)
        {
            Data = student;
        }
    }

    class DoublyLinkedList
    {
        private Node head;
        private Node tail;

        public void AddFirst(Student student)
        {
            Node node = new Node(student);

            if (head == null)
            {
                head = tail = node;
                return;
            }

            node.Next = head;
            head.Prev = node;
            head = node;
        }

        public void AddLast(Student student)
        {
            Node node = new Node(student);

            if (head == null)
            {
                head = tail = node;
                return;
            }

            tail.Next = node;
            node.Prev = tail;
            tail = node;
        }

        //to display all student
        public void DisplayAll()
        {
            if (head == null)
            {
                Console.WriteLine("List is empty");
                return;
            }

            Node current = head;
            while (current != null)
            {
                PrintStudent(current.Data);
                current = current.Next;
            }
        }

        //search student by grade
        public void SearchByGrade(Grade grade)
        {
            Node current = head;
            bool found = false;

            while (current != null)
            {
                if (current.Data.Grade == grade)
                {
                    PrintStudent(current.Data);
                    found = true;
                }
                current = current.Next;
            }

            if (!found)
                Console.WriteLine("No student found with this grade");
        }


        //search student by grade above 85 
        public void DisplayAbove85()
        {
            Node current = head;
            bool found = false;

            while (current != null)
            {
                if (current.Data.Result > 85)
                {
                    PrintStudent(current.Data);
                    found = true;
                }
                current = current.Next;
            }

            if (!found)
                Console.WriteLine("No students above 85");
        }

        //to delete student by id
        public void DeleteById(int id)
        {
            Node current = head;

            while (current != null)
            {
                if (current.Data.Id == id)
                {
                    if (current == head)
                        head = current.Next;

                    if (current == tail)
                        tail = current.Prev;

                    if (current.Prev != null)
                        current.Prev.Next = current.Next;

                    if (current.Next != null)
                        current.Next.Prev = current.Prev;

                    Console.WriteLine("Student deleted successfully");
                    return;
                }
                current = current.Next;
            }

            Console.WriteLine("Student not found");
        }

        //to sort students by name
        public void SortByName()
        {
            if (head == null) return;

            bool swapped;
            do
            {
                swapped = false;
                Node current = head;

                while (current.Next != null)
                {
                    if (string.Compare(
                        current.Data.Name,
                        current.Next.Data.Name,
                        StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        Swap(current, current.Next);
                        swapped = true;
                    }
                    current = current.Next;
                }
            } while (swapped);
        }

        //to sort students by grade
        public void SortByGrade()
        {
            if (head == null) return;

            bool swapped;
            do
            {
                swapped = false;
                Node current = head;

                while (current.Next != null)
                {
                    if (current.Data.Grade > current.Next.Data.Grade)
                    {
                        Swap(current, current.Next);
                        swapped = true;
                    }
                    current = current.Next;
                }
            } while (swapped);
        }

        private void Swap(Node a, Node b)
        {
            Student temp = a.Data;
            a.Data = b.Data;
            b.Data = temp;
        }

        
        private void PrintStudent(Student s)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"ID     : {s.Id}");
            Console.WriteLine($"Name   : {s.Name}");
            Console.WriteLine($"Result : {s.Result}");
            Console.WriteLine($"Grade  : {s.Grade}");
        }
    }

    class Program
    {
        static void Main()
        {
            DoublyLinkedList list = new DoublyLinkedList();

            Console.WriteLine("Enter 5 students");
            for (int i = 0; i < 5; i++)
                list.AddLast(CreateStudent());

            while (true)
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1- View all students");
                Console.WriteLine("2- Add student at first");
                Console.WriteLine("3- Add student at last");
                Console.WriteLine("4- Sort by name");
                Console.WriteLine("5- Sort by grade");
                Console.WriteLine("6- Search by grade");
                Console.WriteLine("7- Show students above 85");
                Console.WriteLine("8- Delete student by ID");
                Console.WriteLine("0- Exit");
                Console.Write("Choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        list.DisplayAll();
                        break;

                    case "2":
                        list.AddFirst(CreateStudent());
                        break;

                    case "3":
                        list.AddLast(CreateStudent());
                        break;

                    case "4":
                        list.SortByName();
                        Console.WriteLine("Sorted by name now press 1 to view all the students sorted by name");
                        break;

                    case "5":
                        list.SortByGrade();
                        Console.WriteLine("Sorted by grade now press 1 to view all the students sorted by grade");
                        break;

                    case "6":
                        Console.Write("Enter grade (0-Bad, 1-Good, 2-VeryGood, 3-Excellent): ");
                        Grade g = (Grade)int.Parse(Console.ReadLine());
                        list.SearchByGrade(g);
                        break;

                    case "7":
                        list.DisplayAbove85();
                        break;

                    case "8":
                        Console.Write("Enter student ID: ");
                        int id = int.Parse(Console.ReadLine());
                        list.DeleteById(id);
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }

        static Student CreateStudent()
        {
            Student s = new Student();

            Console.Write("Student ID: ");
            s.Id = int.Parse(Console.ReadLine());

            Console.Write("Student Name: ");
            s.Name = Console.ReadLine();

            Console.Write("Exam 1 mark: ");
            s.Exam1 = double.Parse(Console.ReadLine());

            Console.Write("Exam 2 mark: ");
            s.Exam2 = double.Parse(Console.ReadLine());

            s.Result = (s.Exam1 + s.Exam2) / 2;

            Console.WriteLine("Grade (0-Bad, 1-Good, 2-VeryGood, 3-Excellent): ");
            s.Grade = (Grade)int.Parse(Console.ReadLine());

            return s;
        }
    }
}
