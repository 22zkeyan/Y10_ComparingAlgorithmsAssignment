
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace Y10_ComparingAlgorithmsAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random n = new Random();
            Stopwatch sw = new Stopwatch();
            Console.WriteLine("What size array would you like?");
            int size = Convert.ToInt32(Console.ReadLine()!);
            foreach (int i in CreateArray(size, n))
            {
                Console.Write($"{i}, ");
            }
            Console.WriteLine("\n");
            menu(CreateArray(size, n));

        }
        static int[] CreateArray(int size, Random r)
        {
            int[] array = new int[size];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = r.Next(0, 10000);
            }
            return array;
        }
        static void menu(int[] a)
        {
            Console.WriteLine("Menu options: ");
            Console.WriteLine("1. Linear Search");
            Console.WriteLine("2. Binary search (this will only work with sorted arrays, so use a sorting algorithm first)");
            Console.WriteLine("3. Bubble Sort");
            Console.WriteLine("4. Merge Sort");
            Console.WriteLine("9. Quit");

            Console.Write("Proceed with your option: ");
            int option = Convert.ToInt32(Console.ReadLine()!);
            int num_to_find = 0;
            bool found;
            switch (option)
            {
                case 1:
                    Console.WriteLine("What is your search key/the number you want to find?");
                    num_to_find = Convert.ToInt32(Console.ReadLine()!);
                    found = LinearSearch(a, num_to_find);
                    if (found)
                    {
                        Console.WriteLine("It was found, woohoo");
                    }
                    else
                    {
                        Console.WriteLine("It wasn't found :(");
                    }
                    break;
                case 2:
                    Console.WriteLine("What is your search key/the number you want to find?");
                    num_to_find = Convert.ToInt32(Console.ReadLine()!);
                    found = BinarySearch(a, num_to_find);
                    if (found)
                    {
                        Console.WriteLine("It was found, woohoo");
                    }
                    else
                    {
                        Console.WriteLine("It wasn't found :(");
                    }
                    break;
                case 3:
                    BubbleSort(a);
                    Console.WriteLine("Would you like to do a searching algorithm now? \nOptions: \n1. Linear Search \n2. Binary search \n9. Exit");
                    switch (Convert.ToInt32(Console.ReadLine()!))
                    {
                        case 1:
                            Console.WriteLine("What is your search key/the number you want to find?");
                            num_to_find = Convert.ToInt32(Console.ReadLine()!);
                            found = LinearSearch(a, num_to_find);
                            if (found)
                            {
                                Console.WriteLine("It was found, woohoo");
                            }
                            else
                            {
                                Console.WriteLine("It wasn't found :(");
                            }
                            break;
                        case 2:
                            Console.WriteLine("What is your search key/the number you want to find?");
                            num_to_find = Convert.ToInt32(Console.ReadLine()!);
                            found = BinarySearch(a, num_to_find);
                            if (found)
                            {
                                Console.WriteLine("It was found, woohoo");
                            }
                            else
                            {
                                Console.WriteLine("It wasn't found :(");
                            }
                            break;
                        case 9:
                            Console.WriteLine("good riddance");
                            break;
                    }
                    break;
                case 4:
                    MergeSortRecursive(a, a[0], a[a.Length - 1]);
                    Console.WriteLine("Would you like to do a searching algorithm now? \nOptions: \n1. Linear Search \n2. Binary search \n9. Exit");
                    switch (Convert.ToInt32(Console.ReadLine()!))
                    {
                        case 1:
                            Console.WriteLine("What is your search key/the number you want to find?");
                            num_to_find = Convert.ToInt32(Console.ReadLine()!);
                            found = LinearSearch(a, num_to_find);
                            if (found)
                            {
                                Console.WriteLine("It was found, woohoo");
                            }
                            else
                            {
                                Console.WriteLine("It wasn't found :(");
                            }
                            break;
                        case 2:
                            Console.WriteLine("What is your search key/the number you want to find?");
                            num_to_find = Convert.ToInt32(Console.ReadLine()!);
                            found = BinarySearch(a, num_to_find);
                            if (found)
                            {
                                Console.WriteLine("It was found, woohoo");
                            }
                            else
                            {
                                Console.WriteLine("It wasn't found :(");
                            }
                            break;
                        case 9:
                            Console.WriteLine("good riddance");
                            break;
                    }
                    break;
                case 9:
                    Console.WriteLine("Good riddance");
                    break;
            }
        }

        static void BubbleSort(int[] a)
        {
            int length = a.Length;
            while (length > 1)
            {
                int last_swap = 0;
                for (int i = 0; i < length - 2; i++)
                {
                    if (a[i] > a[i + 1])
                    {
                        int temp = a[i];
                        a[i] = a[i + 1];
                        a[i + 1] = temp;
                        last_swap = i + 1;
                    }
                }
                length = last_swap;
            }
            Console.Write("Sorted array: ");
            foreach (int i in a)
            {
                Console.Write($"{i}, ");
            }
        }
        static void Merge(int[] a, int low, int mid, int high)
        {
            int i, j, k;
            int num1 = mid - low + 1;
            int num2 = high - mid;
            int[] L = new int[num1];
            int[] R = new int[num2];
            for (i = 0; i < num1; i++)
            {
                L[i] = a[low + i];
            }
            for (j = 0; j < num2; j++)
            {
                R[j] = a[mid + j + 1];
            }
            i = 0;
            j = 0;
            k = low;
            while (i < num1 && j < num2)
            {
                if (L[i] <= R[j])
                {
                    a[k] = L[i];
                    i++;
                }
                else
                {
                    a[k] = R[j];
                    j++;
                }
                k++;
            }
            while (i < num1)
            {
                a[k] = L[i];
                i++;
                k++;
            }
            while (j < num2)
            {
                a[k] = R[j];
                j++; k++;
            }
        }
        static void MergeSortRecursive(int[] a, int low, int high)
        {
            if (low < high)
            {
                int mid = (low + high) / 2;
                MergeSortRecursive(a, low, mid);
                MergeSortRecursive(a, mid + 1, high);
                Merge(a, low, mid, high);
            }
            Console.Write("Sorted array: ");
            foreach (int i in a)
            {
                Console.Write($"{i}, ");
            }
        }
        static bool LinearSearch(int[] a, int numToFind)
        {
            int index = 0; //sets index to 0 (start of algorithm)
            while (index < a.Length && a[index] < numToFind) //checks if the index hasn't exceeded the length of the array and the search key hasn't been found (if the element at the index is less than the search key)
            {
                index++; //changes index by 1
                if (index >= a.Length && a[index] != numToFind) //checks if the index has exceeded the length of the array and the search key hasn't been found
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            return false;
            
        }
        static bool BinarySearch(int[] a, int numToFind)
        {
            int low = 0; //sets the lowest possible search index to 0
            int high = a.Length - 1; //sets the highest possible index to the last index of the array
            while (low <= high) //checks if the element at the LPP is less than or equal to the element at the HPP
            {
                int mid = (low + high) / 2; //sets the median/middle index value
                if (a[mid] == numToFind) //checks if the element at the midpoint is equal to the search key
                {
                    Console.WriteLine("Search key found at index " + mid); //alerts the user that the search key has been found
                    return true;
                }
                else if (a[mid] < numToFind) //if the search key hasn't been found, check if the element at the midpoint is less than the search key
                {
                    low = mid + 1; //if it is, set the new LPP to one index above the midpoint
                }
                else
                {
                    high = mid - 1; //if it isn't (i.e. > search key), set the new HPP to one index below the midpoint
                }
            }
            return false;
        }

    }
}
