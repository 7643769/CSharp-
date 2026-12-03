namespace 成员属性
{
    class Person
    {
        private string name;
        private int age;
        private int money;
        private bool sex;
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }
        public int Money
        {
            get
            {
                return money;
            }
            set
            {
                if (value < 0)
                {
                    value = 0;
                    Console.WriteLine("数字无效，已强制为零");
                }
                money = value;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Person a = new Person();
            a.Name="阿源";
            Console.WriteLine(a.Name);
        }
    }
}
