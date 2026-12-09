namespace 静态类和静态构造函数
{
    static class TestStatic
    {
        public static int testIndex = 0;
        public static void TestFun()
        {

        }
        public static int TestIndex
        {
            get;
            set;
        }
        static TestStatic()
        {
            Console.WriteLine("静态构造函数");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
