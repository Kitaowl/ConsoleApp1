namespace ConsoleApp1 // przesotrzeń
{
    internal class Program // nazwa pliku
    {
        static void Main()
        {

            Console.WriteLine("Hello, World!");

            string imie = "Szymon";
            int age = 44;
            double weight = 68.7; // liczba z przecinkiem

            //string[] tablica = { "objekt1", "objekt2", "objekt3" };
            string[] imiona = ["objekt1", "objekt2", "objekt3"];

            // wyświetla w konsoli wszystkie imiona z tablicy
            for (int i = 0; i < imiona.Length; i++)
            {
                Console.Write(imiona[i] + ", ");
            }

            Console.WriteLine();
            Console.WriteLine("======================");

            int[] liczby = [50, 2, 10, 15, 20, 25, 100];
            int suma = 0;
            for (int i = 0; i < liczby.Length; i++)
            {
                //Console.WriteLine(liczby[i]);
                suma = liczby[i] + suma;
                //suma += liczby[i];
            }


            Console.WriteLine("Suma liczb: " + suma);

            // Wyświetl każdą liczbę z tablicy
            // a potem wyświetl każdą liczbę, ale przemnożoną przez 2

            Console.WriteLine();
            Console.WriteLine("======================");

            for (int i = 0; i < liczby.Length; i++)
            {
                Console.Write(liczby[i] + ", ");
                Console.Write(liczby[i] * 2 + " | ");
            }

            //[5, 10, 15, 20, 25]
            int max = liczby[0];
            int min = liczby[0];
            for (int i = 0; i < liczby.Length; i++)
            {
                if (liczby[i] > max)
                {
                    max = liczby[i];   
                }
            }

            for (int i = 1; i < liczby.Length; i++)
            {
                if (liczby[i] < min)
                {
                    min = liczby[i];
                }
            }

            Console.WriteLine("Największa liczba z tablicy to: " + max);
            Console.WriteLine("Najmniejsza liczba z tablicy to: " + min);

            Console.WriteLine("========= Zadanie 3 =============");

            //string[] imiona = ["objekt1", "objekt2", "objekt3"];
            Console.WriteLine("Liczby w kolejności od lewej do prawej")
        }
    }
}
