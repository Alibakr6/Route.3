using System.Drawing;

namespace Route._3
{
    internal class Program
    {
        static void Main(string[] args)

        {

            #region Demo
            #region Loop statment 

            //Console.WriteLine("1");
            //Console.WriteLine("2"); 
            //Console.WriteLine("3");
            //Console.WriteLine("4");
            //Console.WriteLine("5");
            //Console.WriteLine("6");
            //Console.WriteLine("7");
            //Console.WriteLine("8");
            //Console.WriteLine("9");
            //Console.WriteLine("10");
            /************************/

            //for (int i = 1; i <= 10; i++)
            //{
            //    Console.WriteLine(i);
            //}



            #endregion

            #region for - foreach 
            //int[] Numbers = { 1, 2, 3 , 4 , 5 , 6 , 7 , 8 , 9 , 10 };

            //for (int i = 0; i < Numbers.Length; i++)
            //{   

            //    Numbers[i] += 10; /*valid because we can change the indexes inisde our array  */

            //    if (Numbers[i] == 5)
            //    {
            //        break ; /* it will print until 4 and stop */
            //    }

            //    if (Numbers[i] == 5)
            //    {
            //        continue; /* it will print all except 5  */
            //    }

            //    Console.WriteLine(Numbers[i]);
            //    Console.WriteLine(Numbers[i] + 10) ; /*we can change normally in the the way of printing */
            //}

            /******************************************/

            //foreach (int Number in Numbers)
            //{
            //    Numbers += 10;              /*Invalid in for each to do operation inside our array because it take copy of array not changeing the original one */ 
            //    Console.WriteLine(Number);
            //    Console.WriteLine(Number + 10); /*we can change normally in the the way of printing */
            //}
            #endregion

            #region while - do while 
            //int Number;
            //bool Flag;
            //do
            //{
            //    Console.WriteLine("Enter Even number ");
            //    Flag = int.TryParse(Console.ReadLine(), out Number);
            //} while (Number % 2 == 1 || !Flag );

            //Console.WriteLine($"{Number} is Even number ");

            /*****************************************************************/
            //int Number = 3; 
            //bool Flag = false;
            //while (Number%2 == 1 || !Flag)
            //{
            //    Console.WriteLine("Enter Even Number");
            //    Flag = int.TryParse(Console.ReadLine(), out Number);
            //}

            //Console.WriteLine($"{Number} is Even Number");

            #endregion

            #region String 
            //string name01 = "Ahmed";
            //string name02 = "Ahmed";
            //Console.WriteLine(name01);
            //Console.WriteLine($"name01 => {name01.GetHashCode()}");
            //Console.WriteLine(name02);
            //Console.WriteLine($"name02 => {name02.GetHashCode()}");

            ///*****************************************************************/
            //Console.WriteLine("****///////****");

            //name01 = name02;
            //Console.WriteLine(name01);
            //Console.WriteLine($"name01 => {name01.GetHashCode()}");
            //Console.WriteLine(name02);
            //Console.WriteLine($"name02 => {name02.GetHashCode()}");

            ///*****************************************************************/
            //name01 = "mostafa";
            //Console.WriteLine($"name01 => {name01.GetHashCode()}");
            //Console.WriteLine(name02);
            //Console.WriteLine($"name02 => {name02.GetHashCode()}");

            ///****************************************************************/
            //string name = "Hello"; 
            //Console.WriteLine(name);
            //Console.WriteLine(name.GetHashCode());

            //name += " Route "; 
            //Console.WriteLine(name);
            //Console.WriteLine(name.GetHashCode());

            #endregion

            #region stringbuilder 
            //StringBuilder Name ;
            //Name = new StringBuilder("hello");

            //Console.WriteLine(Name);
            //Console.WriteLine(name.GetHashCode());

            //Name += "Route";  /*not allowed */
            //Name.Append("Route"); /*instead of it */

            //Console.WriteLine(Name);
            //Console.WriteLine(name.GetHashCode());

            #endregion

            #region stringbuilder method 
            //StringBuilder message = new StringBuilder();

            //message.Append("to route");
            //message.AppendLine("mostafa");
            //message.AppendLine("hany");

            //message.Remove("0,7");
            //message.Insert(0, "hellp");
            //Console.WriteLine(message);


            //int age = 20;
            //string name = "ali";
            //message.AppendFormat("Name , {0} , {1} " , name , age);
            //Console.WriteLine(message);

            //message.AppendJoin("/","mohamed","Hany","mahmoud");



            #endregion

            #region Array 1 D 
            //int[] Numbers = new int[3] { 1, 2, 3 };
            //int[] Numbers = new int[] { 1, 2, 3 };
            //int[] Numbers = { 1, 2, 3, 4, 5}; 

            //int[] numbers = new int[3];
            //numbers[0] = 1;
            //numbers[1] = 2;
            //numbers[2] = 3;

            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine($" Enter Element Number {i +1}");
            //    numbers[i] = int.Parse( Console.ReadLine() );

            //}
            //for (int i = 0;i < numbers.Length;i++)
            //{
            //    Console.WriteLine(numbers[i]);
            //}
            //Console.WriteLine(numbers.Length);
            //Console.WriteLine(numbers.Rank);

            #endregion

            #region Array 2 D 

            //int[,] marks = new int[3 , 5];
            //Console.WriteLine(marks.Length);
            //Console.WriteLine(marks.Rank);
            //Console.WriteLine(marks.GetLength(0));
            //Console.WriteLine(marks.GetLength(1));

            //for(int i = 0; i < marks.GetLength(0); i++)
            //{
            //    Console.WriteLine($"Enter subject ({i + 1})");
            //    for (int k = 0; k < marks.GetLength(1); k++)
            //    {
            //        bool  Flag;
            //        Console.WriteLine($"Enter grade ({k + 1})");
            //       Flag = int.TryParse(Console.ReadLine(), out marks[i,k]);

            //        if ( Flag && marks[i,k] >=0 )
            //        {
            //            k++;
            //        }
            //        k = Flag && marks[i,k] >= 0 ? ++k : k;
            //    }
            //}


            //for (int i = 0; i < marks.GetLength(0); i++)
            //{
            //    Console.WriteLine($"grades subject ({i + 1})");
            //    for (int k = 0; k < marks.GetLength(1); k++)
            //    {
            //        Console.WriteLine($"grade subject ({k + 1})");
            //        Console.WriteLine(marks[i, k]);
            //    }
            //}
            #endregion

            #region judged array 
            //int[][] number = new int [3][];

            //number[0] = new int[3] {1,2,3};
            //number[1] = new int[2] { 3, 4 };
            //number[2] = new int [1] { 6 };

            //for (int i = 0; i < number.Length; i++)
            //{
            //    for (int j = 0; j < number[i].Length; j++)
            //    {
            //        Console.WriteLine(number[i][j]);
            //    }
            //}


            #endregion
            #endregion

            #region Assignment4

            #region 1- Write a program that allows the user to insert an integer then print all numbers between 1 to that number
            //Console.WriteLine("Enter your Number :");
            //int Number = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= Number; i++)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion

            #region 2- Write a program that allows the user to insert an integer then print a multiplication table up to 12
            //Console.Write("Enter a number: ");
            //int Number = int.Parse(Console.ReadLine());

            //for (int i = 1; i <= 12; i++)
            //{
            //    Console.WriteLine($"{Number} x {i} = {Number * i}");
            //}

            #endregion

            #region 3- Write a program that allows to user to insert number then print all even numbers between 1 to this number
            //Console.WriteLine("Enter your Number :");
            //int Number = int.Parse(Console.ReadLine());
            //for (int i = 1; i <=Number; i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}
            #endregion

            #region 4- Write a program that takes two integers then prints the power.
            //Console.Write("Enter the base number: ");
            //int baseNumber = int.Parse(Console.ReadLine());

            //Console.Write("Enter the exponent: ");
            //int exponent = int.Parse(Console.ReadLine());

            //double result = Math.Pow(baseNumber, exponent);
            //Console.WriteLine($"{baseNumber} the power of --> {exponent} is {result}");
            #endregion

            #region 5- Write a program to allow the user to enter a string and print the REVERSE of it.

            //Console.Write("Enter a string: ");
            //string input = Console.ReadLine();

            //char[] charArray = input.ToCharArray();
            //Array.Reverse(charArray);
            //string reversedString = new string(charArray);

            //Console.WriteLine($"Reversed string:{reversedString}");
            #endregion

            #region 6- Write a program in C# Sharp to find prime numbers within a range of numbers.

            //Console.Write("Input starting number of range: ");
            //int start = int.Parse(Console.ReadLine());

            //Console.Write("Input ending number of range: ");
            //int end = int.Parse(Console.ReadLine());

            //Console.WriteLine($"The prime numbers between {start} and {end} are:");

            //    for (int num = start; num <= end; num++)
            //    {
            //        if (IsPrime(num))
            //        {
            //            Console.Write(num + " ");
            //        }
            //    }
            //}
            //static bool IsPrime(int number)
            //{
            //    if (number <= 1) return false;
            //    if (number == 2) return true;

            //    for (int i = 2; i <= Math.Sqrt(number); i++)
            //    {
            //        if (number % i == 0) return false;
            //    }

            //    return true;


            #endregion

            #region 7- Write a program in C# Sharp to convert a decimal number into binary without using an array.
            //int n, i ;
            //int[] a = new int[10];
            //Console.WriteLine("Enter The Number To Convert: ");
            //n = Convert.ToInt32(Console.ReadLine());
            //for (i = 0; n > 0; i++)
            //{
            //    a[i] = n % 2;
            //    n = n / 2;
            //}
            //Console.Write("Binary of The Number is: ");
            //for (i=i-1; i >=0; i--)
            //{
            //    Console.Write(a[i]);
            //}
            #endregion

            #region 8- Write a program that prints an identity matrix using for loop, in other words takes a value n from the user and shows the identity table of size n * n.
            //Console.Write("Enter the size of the identity matrix: ");
            //int n = int.Parse(Console.ReadLine());
            //Console.WriteLine($"The identity matrix of size is:{n}");

            //for (int i = 0; i < n; i++)
            //{
            //    for (int j = 0; j < n; j++)
            //    {
            //        if (i == j)
            //        {
            //            Console.Write("1 ");
            //        }
            //        else
            //        {
            //            Console.Write("0 ");
            //        }
            //    }
            //    Console.WriteLine();
            //}
            #endregion

            #region 9- Write C# program that Extract a substring from a given string.
            //Console.Write("enter string name :  ");
            //string name = Console.ReadLine();
            //string substring = name.Substring (7,5);
            //Console.WriteLine(substring);
            #endregion

            #region 10- Write C# program that take two string variables and print them as one variable.
            //string firstString;
            //string secondString;
            //Console.WriteLine("Enter the first string:");
            //firstString = Console.ReadLine();
            //Console.WriteLine("Enter the second string:");
            //secondString = Console.ReadLine();
            //string combinedString = firstString + secondString;
            //Console.WriteLine($"Combined String:{combinedString}");
            #endregion

            #region 11- Write a program that prints an identity matrix using for loop, in other words takes a value n from the user and shows the identity table of size n * n.
            //Console.Write("Enter the size of the identity matrix: ");
            //int n = int.Parse(Console.ReadLine());
            //Console.WriteLine($"The identity matrix of size is:{n}");

            //for (int i = 0; i < n; i++)
            //{
            //    for (int j = 0; j < n; j++)
            //    {
            //        if (i == j)
            //        {
            //            Console.Write("1 ");
            //        }
            //        else
            //        {
            //            Console.Write("0 ");
            //        }
            //    }
            //    Console.WriteLine();
            //}
            #endregion

            #region 12- Write a program in C# Sharp to find the sum of all elements of the array.

            //Console.Write("Enter the number of elements in the array: ");
            //int n = int.Parse(Console.ReadLine());

            //int[] array = new int[n];
            //Console.WriteLine("Enter the elements of the array:");

            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write("Element[0]: ", i);
            //    array[i] = int.Parse(Console.ReadLine());
            //}

            //int sum = 0;
            //for (int i = 0; i < n; i++)
            //{
            //    sum += array[i];
            //}

            //Console.WriteLine($"The sum of all elements in the array is:{sum}");
            #endregion

            #region 13- Write a program in C# Sharp to merge two arrays of the same size sorted in ascending order.
            //Console.Write("Enter the size of the arrays: ");
            //int size = int.Parse(Console.ReadLine());

            //int[] array1 = new int[size];
            //int[] array2 = new int[size];

            //Console.WriteLine("Enter elements of the first array in ascending order:");
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write("Element[{0}]: ", i);
            //    array1[i] = int.Parse(Console.ReadLine());
            //}

            //Console.WriteLine("Enter elements of the second array in ascending order:");
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write("Element[{0}]: ", i);
            //    array2[i] = int.Parse(Console.ReadLine());
            //}

            //int[] mergedArray = new int[2 * size];
            //int index1 = 0, index2 = 0, indexMerged = 0;

            //while (index1 < size && index2 < size)
            //{
            //    if (array1[index1] <= array2[index2])
            //    {
            //        mergedArray[indexMerged++] = array1[index1++];
            //    }
            //    else
            //    {
            //        mergedArray[indexMerged++] = array2[index2++];
            //    }
            //}

            //while (index1 < size)
            //{
            //    mergedArray[indexMerged++] = array1[index1++];
            //}

            //while (index2 < size)
            //{
            //    mergedArray[indexMerged++] = array2[index2++];
            //}

            //Console.WriteLine("The merged array in ascending order is:");
            //for (int i = 0; i < mergedArray.Length; i++)
            //{
            //    Console.Write(mergedArray[i] + " ");
            //}
            #endregion

            #region 14- Write a program in C# Sharp to count the frequency of each element of an array.
            //Console.Write("Enter the number of elements in the array: ");
            //int n = int.Parse(Console.ReadLine());

            //int[] array = new int[n];
            //Console.WriteLine("Enter the elements of the array:");

            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write("Element[{0}]: ", i);
            //    array[i] = int.Parse(Console.ReadLine());
            //}

            //Dictionary<int, int> frequency = new Dictionary<int, int>();

            //for (int i = 0; i < n; i++)
            //{
            //    if (frequency.ContainsKey(array[i]))
            //    {
            //        frequency[array[i]]++;
            //    }
            //    else
            //    {
            //        frequency[array[i]] = 1;
            //    }
            //}

            //Console.WriteLine("The frequency of each element is:");
            //foreach (var item in frequency)
            //{
            //    Console.WriteLine("Element {0} occurs {1} times", item.Key, item.Value);
            //}
            #endregion

            #region 15- Write a program in C# Sharp to find maximum and minimum element in an array.
            //Console.Write("Enter the number of elements in the array: ");
            //int n = int.Parse(Console.ReadLine());

            //int[] array = new int[n];
            //Console.WriteLine("Enter the elements of the array:");

            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write("Element[0]: ", i);
            //    array[i] = int.Parse(Console.ReadLine());
            //}

            //int max = array[0];
            //int min = array[0];

            //for (int i = 1; i < n; i++)
            //{
            //    if (array[i] > max)
            //    {
            //        max = array[i];
            //    }
            //    if (array[i] < min)
            //    {
            //        min = array[i];
            //    }
            //}

            //Console.WriteLine($"The maximum element in the array is: {max}");
            //Console.WriteLine($"The minimum element in the array is: {min}");
            #endregion

            #region 16- Write a program in C# Sharp to find the second largest element in an array.
            //int[] number = { 13, 23, 39, 4, 65, 66, 7, 58, 20, 10, 11, 12, 76 };
            //Array.Sort(number);
            //Console.WriteLine(number[number.Length - 2]);
            #endregion

            #region 17- Consider an Array of Integer values with size N, having values as in this Example.
            //int num = int.Parse(Console.ReadLine());
            //int[] numbers = new int[num];

            //for (int i = 0; i < num; i++)
            //    numbers[i] = int.Parse(Console.ReadLine());

            //int distance = 0;
            //int Number = 0;
            //int index1 = 0;
            //int index2 = 0;

            //for (int i = 0; i < num; i++)
            //{
            //    for (int j = 0; j < i; j++)
            //    {
            //        if (numbers[j] == numbers[i])
            //        {
            //            int res = i - (j + 1);

            //            if (distance < res)
            //            {
            //                distance = res;
            //                Number = numbers[i];
            //                index1 = i;
            //                index2 = j;
            //            }
            //        }
            //    }
            //}
            //Console.WriteLine($"the longest distance between index {index1} and {index2} of number {Number} is {distance}");
            #endregion

            #region 18-
            //Console.Write("Enter the number of rows: ");
            //int rows = int.Parse(Console.ReadLine());

            //Console.Write("Enter the number of columns: ");
            //int columns = int.Parse(Console.ReadLine());

            //int[,] firstArray = new int[rows, columns];
            //int[,] secondArray = new int[rows, columns];

            //Console.WriteLine("Enter the elements of the first array:");

            //for (int i = 0; i < rows; i++)
            //{
            //    for (int j = 0; j < columns; j++)
            //    {
            //        Console.Write("Element[{0},{1}]: ", i, j);
            //        firstArray[i, j] = int.Parse(Console.ReadLine());
            //    }
            //}

            //for (int i = 0; i < rows; i++)
            //{
            //    for (int j = 0; j < columns; j++)
            //    {
            //        secondArray[i, j] = firstArray[i, j];
            //    }
            //}

            //Console.WriteLine("The elements of the second array are:");

            //for (int i = 0; i < rows; i++)
            //{
            //    for (int j = 0; j < columns; j++)
            //    {
            //        Console.Write(secondArray[i, j] + " ");
            //    }
            //    Console.WriteLine();
            //}
            #endregion

            #region 19- Write a Program to Print One Dimensional Array in Reverse Order.
            //Console.Write("Enter the number of elements in the array: ");
            //int n = int.Parse(Console.ReadLine());

            //int[] array = new int[n];
            //Console.WriteLine("Enter the elements of the array:");

            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write("Element[0]: ", i);
            //    array[i] = int.Parse(Console.ReadLine());
            //}

            //Console.WriteLine("The array in reverse order is:");
            //for (int i = n - 1; i >= 0; i--)
            //{
            //    Console.Write(array[i] + " ");
            //}
            #endregion

            #endregion


        }


    }
}
