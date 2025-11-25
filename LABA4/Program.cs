using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace LABA4
{
    public class Z1
    {
        public int[] ns;
        public int n;
        public Z1(int n1)
        {
            n = n1;
            ns = new int[n];
            ns[0] = 123;
            ns[1] = 2;
            ns[2] = 11223;
            ns[3] = 21;
            ns[4] = 1123;
        }
        public void FillUpTheArray()
        {
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Enter the array [{i + 1}]: ");
                ns[i] = Int32.Parse(Console.ReadLine());
            }
        }
        public void FlipMinMax()
        {
            int minIndex = 0;
            int min = ns[0];
            for (int i = 0; i < n; i++)
            {
                if (ns[i] < min)
                {
                    min = ns[i];
                    minIndex = i;
                }
            }
            int maxIndex = 0;
            int max = ns[0];
            for (int i = 0; i < n; i++)
            {
                if (ns[i] > max)
                {
                    max = ns[i];
                    maxIndex = i;
                }
            }

            int temp = ns[maxIndex];
            ns[maxIndex] = ns[minIndex];
            ns[minIndex] = temp;
        }
        public void Show()
        {
            Console.WriteLine("Updated array.");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Array [{i + 1}]: {ns[i]}\n");
            }
        }
    }

    public class Maining
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the array size: ");
            int n = Int32.Parse(Console.ReadLine());
            Z1 zadanie = new Z1(n);
            zadanie.FillUpTheArray();
            zadanie.FlipMinMax();
            zadanie.Show();
        }
    }
}


