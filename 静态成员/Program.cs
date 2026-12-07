namespace 静态成员
{
    class Test
    {
        public const float G = 9.8f;
        public static float PI = 3.1415926f;
        public int testTnt = 100;
        public static float CalcCircle(float r)
        {
            return PI * r * r;
        }
        public void TestFun()
        {
            Console.WriteLine("123");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("静态成员");
            Console.WriteLine(Test.PI);
        }
    }
}
