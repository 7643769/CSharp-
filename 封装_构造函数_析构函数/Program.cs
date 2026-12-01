namespace 封装_构造函数_析构函数
{
    class Person
    {
        public string name;
        public int age;
        public Person(string name)
        {
            this.name = name;
        }
        public Person(string name,int age)
        {
            this.name = name;
            this.age = age;
        }
    }
    class Student
    {
        public string name;
        public int num;
        public int age;
        public Student deskmate;
        public void Study()
        {
            Console.WriteLine($"{name}正在学习......");
        }
    }
    enum E_Major
    {
        math,
        english,
        computer
    }
    class Class
    {
        public E_Major MajorName;
        public int[] roomspace;
        public Student[] stu;
        public  Class(E_Major Major)
        {
            MajorName = Major;
            Console.WriteLine($"学生们正在学习{Major}...");

        }
        public Class(E_Major Major, int[] roomspace) : this(Major)
        {
            this.roomspace = roomspace;
        }

    }
    class Ticket
    {
        double distance;
        double price;
        public Ticket(double distance)
        {
            if (distance < 0)
            {
                distance = 0;
            }
            this.distance = distance;
        }
        public double GetPrice()
        {
            if (distance>0)
            {
                if (distance > 0 && distance <= 100)
                {
                    price = distance;
                }
                else if (distance >= 101 && distance <= 200)
                {
                    price = distance * 0.95;
                }
                else if (distance >= 201 && distance <= 300)
                {
                    price = distance * 0.9;
                }
                else
                {
                    price = distance * 0.8;
                }
            }
            else
            {
                distance = 0;
                price = distance;
            }
            return price;
            
        }
        public void Show()
        {
            Console.WriteLine($"{distance}公里{GetPrice()}块钱");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("构造函数和析构函数");
            //Person a = new Person("芯儿",20);
            //Person b = new Person("舟舟",20);
            //Person c = new Person("阿狡");
            Ticket tk = new Ticket(120);
            //Console.WriteLine($"价格{tk.GetPrice()}");
            tk.Show();
        }
        
    }
}
