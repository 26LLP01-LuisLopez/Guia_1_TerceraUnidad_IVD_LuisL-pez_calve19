using System;

class Program
{
    static void Main()
    {
        int[] numerosEnteros = new int[8];
        int indice;
        int numeroMayor = 0;
        int posicionMayor = 0;
        for (indice = 0; indice < 8; indice++)
        {
            Console.Write("Ingrese el número " + (indice + 1) + ": ");
            numerosEnteros[indice] = int.Parse(Console.ReadLine());
            if (indice == 0)
            {
                numeroMayor = numerosEnteros[indice];
                posicionMayor = indice;
            }
            else
            {
                if (numerosEnteros[indice] > numeroMayor)
                {
                    numeroMayor = numerosEnteros[indice];
                    posicionMayor = indice;
                }
            }
        }
        Console.WriteLine("El número mayor es: " + numeroMayor);
        Console.WriteLine("Se encuentra en la posición: " + (posicionMayor + 1));
    }
}