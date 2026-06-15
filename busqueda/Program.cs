using System;

    class Program
    {
        static void Main()
        {
            int[] num = new int[5];

            for (int i = 0; i < 5; i++) 
            {
                Console.WriteLine("Ingrese un numero: ");
                num[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("Ingrese el numero que busca: ");
            int buscar = Convert.ToInt32(Console.ReadLine());

            int posi = 0;
            bool encon = false;

            while (posi < 5 && !encon)
            {
                if (num[posi] == buscar)
                {
                    encon = true;
                }
                else
                {
                    posi++;
                }
            }

            if (encon)
            {
                Console.WriteLine("El numero se encuentra en la posicion: " + posi);
            }
            else
            {
                Console.WriteLine("No se encontró");

            }
        }

    }
