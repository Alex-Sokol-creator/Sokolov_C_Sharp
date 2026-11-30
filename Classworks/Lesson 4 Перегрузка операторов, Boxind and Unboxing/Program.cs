namespace Lesson_4_Перегрузка_операторов__Boxind_and_Unboxing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            object[] arr = { 10, 13, 65, 9.0 };

            int num = 10;
            object obj = num; // boxing

            int num2 = (int)obj;
            */
            /*

            Vector v = new(10,-5);

            (-v).PrintVector();

            Vector v2 = new(3, 15);

            (v +  v2).PrintVector();

            v += v2;

            v.PrintVector();

            (v * 3).PrintVector();
            // (3 * v).PrintVector();

            Vector v3 = v;

            Console.WriteLine(object.ReferenceEquals(v, v3));

            v3 *= 2;

            v.PrintVector();

            Console.WriteLine(v.Equals(v3));

            int num1 = 0;
            int num2 = num1;
            Console.WriteLine(object.ReferenceEquals(num1, num2));

            Console.WriteLine((double)v);

            Vector v4 = 8.6;
            */

            Row r = new(10, new Vector(10, 4), true);

            Console.WriteLine(r[1]);
        }
    }
}
