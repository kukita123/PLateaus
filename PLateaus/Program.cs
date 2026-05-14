using System;
/*
 1. задача - да се намери първата площадка в масив от цели числа
2. задача - да се преброят площадките в масив
3. задача - да се намери най-дългата площадка в масив
 */
namespace PLateaus
{
    class Program
    {
        static void FirstPlateau(int[] array)
        {
            int startIndex = 0;
            int endIndex = 0;
            int value = array[0];
            for (int i = 0; i < array.Length - 1; i++)
            {
                if(array[i] == array[i + 1]) 
                { 
                    value = array[i];
                    startIndex = i;
                    while(i < array.Length - 1 && array[i] == array[i + 1])
                    {  
                        i++;
                    }
                endIndex = i;
                break;
                }                
            }
            if (startIndex == endIndex)
                Console.WriteLine("\nNo plateau found");
            else
            {
                Console.WriteLine("\nFirst Plateau:");
                Console.WriteLine("Start index: {0}", startIndex);
                Console.WriteLine("End index: {0}", endIndex);
                Console.WriteLine("Plateau value: {0}", value);
            }            
        }
        static int CountPlateaus(int[] array)
        {
            int count = 0;

            for (int i = 0; i < array.Length - 1; i++)
            {
                if (array[i] == array[i + 1])
                {

                    while (i < array.Length - 1 && array[i] == array[i + 1])
                    {
                        i++;
                    }
                    count++;
                }
            }
            return count;
        }
        static void LongestPlateau(int[] array)
        {
            int startIndex = 0;
            int endIndex = 0;
            int value = array[0];
            int maxLength = 0;
            for (int i = 0; i < array.Length - 1; i++)
            {
                if (array[i] == array[i + 1])
                {
                    value = array[i];
                    startIndex = i;
                    while (i < array.Length - 1 && array[i] == array[i + 1])
                    {
                        i++;
                    }
                    endIndex = i;
                    maxLength = endIndex - startIndex;
                }

                if (maxLength < endIndex - startIndex)
                maxLength = endIndex - startIndex;
            }
            
            if (maxLength == 0)
                Console.WriteLine("\nNo plateau found");
            else 
            {
                Console.WriteLine("\nMax Plateau:");
                Console.WriteLine("Start index: {0}", startIndex);
                Console.WriteLine("End index: {0}", endIndex);
                Console.WriteLine("Plateau value: {0}", value);
                Console.WriteLine("Plateau length: {0}", maxLength + 1);
            }
        }
        static void Main(string[] args)
        {
            int[] array = { -13, 6, 4, 4, 4, -8, 5, 5, 9, -6, -6, -6, -6 };
            FirstPlateau(array);
            Console.WriteLine("\nPlateaus count: " + CountPlateaus(array));
            LongestPlateau(array);
        }
    }
}
