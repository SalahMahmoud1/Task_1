using System;

namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Char Function_Key=' ';
            do
            {
                Console.WriteLine("P - Print numbers");
                Console.WriteLine("A - Add a number");
                Console.WriteLine("M - Display mean of the numbers");
                Console.WriteLine("S - Display the smallest number");
                Console.WriteLine("L - Display the largest number");
                Console.WriteLine("Q - Quit");
                Console.WriteLine("Enter your choice:");
                Function_Key = char.ToUpper(Convert.ToChar(Console.ReadLine()));
                List<int> list_Num = new List<int>() { 7, 8, 9, 11, 5, 4 };
                //List<int> list_Num = new List<int>() {  };
                switch (Function_Key)
                {
                    case 'P':
                        Console.Write("[   ");
                        for (int i = 0; i < list_Num.Count; i++)
                        {
                            Console.Write(list_Num[i] + "   ");
                        }
                        Console.Write(" ]");
                        break;
                    case 'A':
                        Console.WriteLine("Please insert the must be add");
                        list_Num.Add(Convert.ToInt32(Console.ReadLine()));
                        Console.WriteLine(list_Num[list_Num.Count - 1] + " Added");
                        break;
                    case 'M':
                        if (list_Num.Count != 0)
                        {
                            double sum = 0;
                            for (int i = 0; i < list_Num.Count; i++)
                            {
                                sum += list_Num[i];
                            }
                            Console.WriteLine("The avarege Value = " + sum / list_Num.Count);
                        }
                        else
                        {
                            Console.WriteLine("Unable to calculate the mean - no data");
                        }
                        break;
                    case 'S':
                        if (list_Num.Count != 0)
                        {
                            int Smallest_No = list_Num[0];
                            for (int i = 1; i < list_Num.Count; i++)
                            {
                                if (list_Num[i] < Smallest_No)
                                {
                                    Smallest_No = list_Num[i];
                                }
                            }
                            Console.WriteLine("The smallest number is " + Smallest_No);
                        }
                        else
                        {
                            Console.WriteLine("Unable to determine the smallest number - list is empty");
                        }
                        break;
                    case 'L':
                        if (list_Num.Count != 0)
                        {
                            int Largest_No = list_Num[0];
                            for (int i = 1; i < list_Num.Count; i++)
                            {
                                if (list_Num[i] > Largest_No)
                                {
                                    Largest_No = list_Num[i];
                                }
                            }
                            Console.WriteLine("The Largest number is " + Largest_No);
                        }
                        else
                        {
                            Console.WriteLine("Unable to determine the smallest number - list is empty");
                        }
                        break;
                    case 'Q':
                        Console.WriteLine("Good By");
                        break;
                    default:
                        Console.WriteLine("No");
                        break;
                }



            } while (Function_Key !='Q' && Function_Key != 'P' && Function_Key != 'A' && Function_Key != 'L'&& Function_Key != 'M' && Function_Key != 'S');


        }
    }
}
