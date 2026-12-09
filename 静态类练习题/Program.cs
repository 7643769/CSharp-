namespace 静态类练习题
{
    static class MathTool{
        const double PI = 3.14;
        public static double CircleArea(double r)
        {
            return PI * r * r;
        }
        public static double CircleLong(double r)
        {
            return PI * 2 * r;
        }
        public static double JuXingArea(double a,double b)
        {
            return a * b;
        }
        public static double JuXingLong(double a,double b)
        {
            return 2* (a+b);
        }
        public static double Abs(double a)
        {
            if (a < 0)
            {
                a = (-1) * a;
            }
            return a;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("静态类练习题");
            Console.WriteLine(MathTool.Abs(-78.5));
            Console.WriteLine(MathTool.CircleArea(3));
            Console.WriteLine(MathTool.CircleLong(6));
            Console.WriteLine(MathTool.JuXingArea(20,30));
            Console.WriteLine(MathTool.JuXingLong(10,20));
        }
    }
}
