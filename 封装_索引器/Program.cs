namespace 封装_索引器
{
    class Person
    {
        private string name;
        private int age;
        private Person[] friends;
        public Person this[int index]
        {
            set
            {
                if(friends ==null)
                {
                    friends = new Person[] { value };
                }
                else if (friends.Length-1<index)
                {
                    friends[friends.Length - 1] = value;
                }
                friends[index] = value;
            }
            get
            {
                if (friends == null)
                {
                    return null;
                }
                else if (friends.Length - 1 < index)
                {
                    return null;
                }
                return friends[index];
            }
        }
        public string Name
        {
            set
            {
                name = value;
            }
            get
            {
                return name;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Person a = new Person();
            a[0] = new Person();
            a[0].Name = "舟舟";
        }
    }
}
