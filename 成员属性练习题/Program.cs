namespace 成员属性练习题
{
    class Person
    {
        private string name;
        private string sex;
        private int age;
        private double cscores;
        private double uscores;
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
        public string Sex
        {
            set
            {
                if (value!="男"&&value!="女")
                {
                    Console.WriteLine("输入的性别不合法，已默认为男");
                    sex = "男";
                }
                else
                {
                    sex = value;
                }
                
            }
            get
            {
                return sex;
            }
        }
        public int Age
        {
            set
            {
                if (value<0)
                {
                    Console.WriteLine("输入的年龄低于最低下限，已经默认为零");
                    age = 0;
                }
                else if(value>150)
                {
                    Console.WriteLine("输入的年龄超出最高上限，已默认为150");
                    age = 150;
                }
                else
                {
                    age = value;
                }
            }
            get
            {
                return age;
            }
        }
        public double Cscores
        {
            set
            {
                if (value <0)
                {
                    Console.WriteLine("输入的CSharp成绩低于最低下限，已经默认为零");
                    cscores = 0;
                }
                else if(value>100){
                    Console.WriteLine("输入的CSharp成绩超出最高上限，已默认为100");
                    cscores = 100;
                }
                else
                {
                    cscores = value;
                }
            }
            get
            {
                return cscores;
            }
        }
        public double Uscores
        {
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("输入的unity成绩低于最低下限，已经默认为零");
                    uscores = 0;
                }
                else if (value > 100)
                {
                    Console.WriteLine("输入的unity成绩超出最高上限，已默认为100");
                    uscores = 100;
                }
                else
                {
                    uscores = value;
                }
            }
            get
            {
                return uscores;
            }
        }
        public void introduce()
        {
            Console.WriteLine($"我叫{name},今年{age}岁了，是{sex}同学");
        }
        public void count()
        {
            double sum = uscores + cscores;
            double avg = sum / 2;
            Console.WriteLine($"{name}的Unity成绩是{uscores}分,CSharp成绩是{cscores}分，总分是{sum}分,平均分是{avg}分");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Person a = new Person();
            a.Age = -1;
            Console.WriteLine(a.Age);
            a.Age = 20;
            a.Name = "舟舟";
            a.Sex = "男";
            a.Cscores = -96;
            Console.WriteLine(a.Cscores);
            a.Uscores = 76;
            a.count();
            a.introduce();

            Person b = new Person();
            b.Name = "芯儿";
            b.Sex = "女";
            b.Age = 21;
            b.Cscores = 92;
            b.Uscores = 89;
            b.introduce();
            b.count();


        }
    }
}
