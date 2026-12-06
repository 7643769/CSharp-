namespace 索引器练习题
{
    class IntArray
    {
        private int[] array;
        private int capacity;
        private int length;
        public IntArray()
        {
            capacity = 5;
            array = new int[capacity];
            length = 0;
        }
        public int Length
        {
            get
            {
                return length;
            }
        }
        public void Add(int a)
        {
            if (length >= capacity)
            {
                int[] temp = new int[capacity * 2];
                for (int i = 0;i<array.Length;i++)
                {
                    temp[i]=array[i];
                }
                array = temp;
                capacity *= 2;
            }
                array[length] = a;
                length++;
            
        }
        public void RemoveAt(int index)
        {
            if (index<0||index>=Length)
            {
                Console.WriteLine("已越界");
                return;
            }
            else
            {
                int i;
                for (i=index;i<=array.Length-2;i++)
                {
                    array[i] = array[i + 1];
                }
                array[length - 1] = 0;
                length--;
            }
        }
        public void Remove(int value)
        { 
            for (int i =0;i<array.Length;i++)
            {
                if(array[i] == value)
                {
                    RemoveAt(i);
                    break;
                }
                
            }
        }
        public int this[int index]
        {
            set
            {
                if (index < 0 || index > length - 1)
                {
                    Console.WriteLine("已越界");
                }
                else
                {
                    array[index] = value;
                }
            }
            get
            {
                if (index<0||index>length-1)
                {
                    Console.WriteLine("已越界");
                    return 0;
                }
                else
                {
                    return array[index];
                }
                
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            IntArray arr = new IntArray();

            arr.Add(10);
            arr.Add(20);
            arr.Add(30);
            arr.Add(40);
            arr.Add(50);
            arr.Add(60);

            arr[2] = 300;
            Console.WriteLine(arr[2]);
            Console.WriteLine(arr[6]);

            arr.RemoveAt(0);
            arr.Remove(300);
            arr.Add(99);

            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
        }
    }
}
                                                                  