using System.Text;

namespace Dz_2_Массивы__строки
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            {
                Console.WriteLine("First Task");
                int[,] array = new int[5, 5];
                Random rand = new Random();
                for (int i = 0; i < 5; i++)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        array[i, j] = rand.Next(-100, 101);
                        Console.Write($"{array[i, j],5}");
                    }
                    Console.WriteLine();
                }
                int min_num = array[0, 0];
                int max_num = array[0, 0];
                int min_index = 0;
                int max_index = 0;
                for (int i = 0; i < 5; i++)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        if (array[i,j] < min_num)
                        {
                            min_num = array[i,j];
                            min_index = i * 5 + j;
                        }
                        if (array[i,j] > max_num)
                        {
                            max_num = array[i,j];
                            max_index = i * 5 + j;
                        }
                    }
                }
                if (min_num > max_num)
                {
                    int buffer = max_num;
                    max_num = min_num;
                    min_num = buffer;
                }
                int sum = 0;
                for (int k = min_index + 1; k < max_index; k++)
                {
                    int row = k / 5;
                    int col = k % 5;
                    sum += array[row, col];
                }

                Console.WriteLine($"\nМинимальный элемент: {min_num} (позиция {min_index})");
                Console.WriteLine($"Максимальный элемент: {max_num} (позиция {max_index})");
                Console.WriteLine($"Сумма элементов между ними: {sum}");
            }

            {
                Console.WriteLine("Second Task");
                Console.WriteLine("Введите арифметический пример (только + или -): ");
                string users_row = Console.ReadLine();
                string current_number = "";
                char action = '+';
                int result = 0;
                foreach(char s in users_row)
                {
                    if (char.IsDigit(s))
                    {
                        current_number += s;
                    }
                    else if (s == '+' || s == '-')
                    {
                        if (string.IsNullOrWhiteSpace(current_number) == false)
                        {
                            int buffer_num = Convert.ToInt32(current_number);
                            if (action == '+')
                            {
                                result += buffer_num;
                            }
                            else
                            {
                                result -= buffer_num;
                            }
                            current_number = "";
                        }
                        action = s;
                    }
                }

                if (string.IsNullOrWhiteSpace(current_number) == false)
                {
                    int buffer_num = Convert.ToInt32(current_number);
                    if (action == '+')
                    {
                        result += buffer_num;
                    }
                    else
                    {
                        result -= buffer_num;
                    }
                    current_number = "";
                }
                Console.WriteLine($"Результат: {result}");
            }

            {
                Console.WriteLine("Third Task");
                string initial_text = "To be, or not to be, that is the question," +
                    "\r\nWhether 'tis nobler in the mind to suffer" +
                    "\r\nThe slings and arrows of outrageous fortune," +
                    "\r\nOr to take arms against a sea of troubles," +
                    "\r\nAnd by opposing end them? To die: to sleep;" +
                    "\r\nNo more; and by a sleep to say we end" +
                    "\r\nThe heart-ache and the thousand natural shocks" +
                    "\r\nThat flesh is heir to, 'tis a consummation\r\nDevoutly to be wish'd. To die, to sleep";
                StringBuilder sb = new StringBuilder();
                string current_word = "";
                string bad_word = "die";
                string str = new string('*', bad_word.Length);
                foreach (char symbol in initial_text)
                {
                    if (char.IsLetter(symbol))
                    {
                        current_word += symbol;
                    }
                    else
                    {
                        if (current_word.ToLower() == bad_word.ToLower())
                        {
                            sb.Append(str);
                        }
                        else
                        {
                            sb.Append(current_word);
                        }
                        sb.Append(symbol);
                        current_word = "";
                    }
                }
                if (current_word.Length > 0)
                {
                    if (current_word.ToLower() == bad_word.ToLower())
                    {
                        sb.Append(str);
                    }
                    else
                    {
                        sb.Append(current_word);
                    }
                }
                Console.WriteLine("Результат работы: ");
                Console.WriteLine(sb.ToString());
            }
        }
    }
}
