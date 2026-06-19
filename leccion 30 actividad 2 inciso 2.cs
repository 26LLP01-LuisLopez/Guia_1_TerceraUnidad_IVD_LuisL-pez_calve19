internal class Program
{
    private static void Main(string[] args)
    {
        int[] numeros = new int[8];
        int numeroMayor = 0;
        int posicionMayor = 0;
        for (int i = 0; i < 8; i++)
        {
            Console.Write("Ingrese el número " + (i + 1) + ": ");
            numeros[i] = int.Parse(Console.ReadLine());
            if (i == 0)
            {
                numeroMayor = numeros[i];
                posicionMayor = i;
            }
            else
            {
                if (numeros[i] > numeroMayor)
                {
                    numeroMayor = numeros[i];
                    posicionMayor = i;
                }
            }
        }
        Console.WriteLine();
        Console.WriteLine("El número mayor es: " + numeroMayor);
        Console.WriteLine("Está en la posición: " + (posicionMayor + 1));
    }
}