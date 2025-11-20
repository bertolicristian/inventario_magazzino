using System.Runtime.CompilerServices;

namespace inventario_magazzino
{
    internal class Program
    {
        static void Stampa_Inventario(string[] arr1, int[] arr2)
        {
            int[] nQ = new int[arr2.Length];
            string[] nP = new string[arr1.Length];

            for (int i = 0; i < arr1.Length; i++)
            {
                Console.Write(arr1[i] + "         ");
            }

            Console.WriteLine(" ");

            for (int i = 0;i < arr2.Length; i++)
            {
                Console.Write(arr2[i] + "             ");
            }
        }

        static void Main(string[] args)
        {
            string[] prodotti = { "uva", "banane", "mele" };
            int[] quantita = { 38, 5, 4 };

            Stampa_Inventario(prodotti, quantita);
        }
    }
}
