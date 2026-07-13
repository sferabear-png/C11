namespace C11
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
        {
            static void Main()
            {
                Console.Write("Введите четырехзначное число: ");
                int number = int.Parse(Console.ReadLine());

                int count = 0;

                if ((number % 10) % 2 == 0) count++;
                if (((number / 10) % 10) % 2 == 0) count++;
                if (((number / 100) % 10) % 2 == 0) count++;
                if (((number / 1000) % 10) % 2 == 0) count++;

                Console.WriteLine("Количество четных цифр = " + count);
            }
        }
    }
    }
}
