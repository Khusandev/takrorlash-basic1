1 dan 1000 gacha bo’lgan toq sonlarni yig’indisini ekranga chiqaradigan dastur tuzing. While loop dan foydalaning!
namespace ConsoleApp23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 1;
            int sum = 0;
            while (n <= 1000)
            {

                if (n % 2 == 1)
                {
                    sum = sum + n;
                    Console.WriteLine(sum);

                }
                n++;
            }
        }

    }
}
Array ichidagi eng katta va eng kichik qiymatlarni ko’paytmasini ekranga chiqaradigan dastur tuzing. For loop dan foydalaning!
using System.ComponentModel.Design;

namespace ConsoleApp23
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] arrayminmax = new int[5];
            Console.WriteLine("5 ta raqam kiriting!:");


            for (int i = 0; i < arrayminmax.Length; i++)
            {
                arrayminmax[i] = Convert.ToInt32(Console.ReadLine());
            }
            int tempmax = 0;
            int tempmin = arrayminmax[0];

            for (int i = 0; i < arrayminmax.Length; i++)

            {
                if (arrayminmax[i] > tempmax)
                {
                    tempmax = arrayminmax[i];
                }
                else if (arrayminmax[i] < tempmin)
                {
                    tempmin = arrayminmax[i];

                }


            }

            Console.WriteLine($"Kupaytma =Eng kichik raqam({tempmin}) * Eng katta raqam({tempmax}) ={tempmin * tempmax}");

        }

    }
}

"Consolga int tipidagi butun son kiritilgan => int x
x!(x factorial) ni hisoblaydigan dastur tuzing.
"
using System.ComponentModel.Design;

namespace ConsoleApp23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("X raqamini, uning Factorialini aniqlash uchun kiriting=");
            int x = Convert.ToInt32(Console.ReadLine());
            int fact = 1;
            for (int i = 1; i <= x; i++)

            {
                fact *= i;

            }


            Console.WriteLine($"int tipidagi kiritilgan raqamni Factoriali (X!= {fact} ga teng!)");

        }

    }
}
