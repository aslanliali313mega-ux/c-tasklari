using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ders2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // bu 1 
            //int[] ededler = { 3, 6, 9, 12, 15, 20, 21 };
            //int say = 0;
            //for (int i = 0; i < ededler.Length; i++)
            //{

            //if (ededler[i] % 2 != 0 && ededler[i] % 3 == 0)
            //{
            // say++;
            //}
            //}
            //Console.WriteLine("Netice: " + say );



            //3 
            //int[] say = { 1, 2, 3 };
            //int[] say2 = { 1, 2, 3, 4 };

            //for (int i = 0; i < say.Length; i++)
            //{
                //{
                    //if (say[i] == say2[j])
                    //{
                        //Console.WriteLine(say[i]);

                       // break;


                    }

        //4

        int[] array = { 5, 2, 3 };

for (int i = 0; i<array.Length; i++)
{
    int min_index = i;

    for (int j = i + 1; j<array.Length; j++)
    {
        if (array[j] < array[min_index])
        {
            min_index = j;
        }
}

int emanet = array[min_index];
array[min_index] = array[i];
array[i] = emanet;
}

Console.WriteLine("Sıralanmış: " + string.Join(", ", array));

                }
            }
