using static System.Runtime.InteropServices.JavaScript.JSType;

namespace simulazione_montecarlo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double A, l1, l2, centroX = 5, centroY = 5, raggio = 3, nLanci = 1000000, x, y, d, areaF;
            int contaPuntiDentro = 0;

            Console.WriteLine("Inserisci base e altezza: ");
            l1 = Convert.ToInt32(Console.ReadLine());
            l2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Inserisci area: ");
            A = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine();
            
            Random rnd = new Random();

            for (int i = 0; i < nLanci; i++)
            {
                x=rnd.Next(0, (int)l1);
                y = rnd.Next(0,(int)l2);

                d=Math.Sqrt((centroX - x) * (centroX - x) + (centroY - y) * (centroY - y));

                if (d < raggio)
                {
                    contaPuntiDentro = contaPuntiDentro + 1;
                }

            }

            areaF = (contaPuntiDentro / nLanci) * A;

            Console.Write("Area cerchio: " + areaF);
        }
    }
}