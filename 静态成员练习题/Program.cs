namespace 静态成员练习题
{
    class Test
    {
        private  Test() {

        }
        private static Test sum = new Test();
        public static Test Sum{
            get
            {
                return sum;
            }
            
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Test t1 = Test.Sum;
            Test t2 = Test.Sum;
            Console.WriteLine(t1==t2);
        }
    }
}
