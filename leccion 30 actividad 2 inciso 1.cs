internal class Program
{
    private static void Main(string[] args)
    {
        int[] edades = new int[7];
        int cantidadMayores = 0;
        for (int indice = 0; indice < 7; indice++)
        {
            Console.Write("Ingrese la edad de la persona " + (indice + 1) + ": ");
            edades[indice] = int.Parse(Console.ReadLine());

            if (edades[indice] >= 18)
            {
                cantidadMayores++;
            }
        }
        Console.WriteLine("Cantidad de personas mayores de edad: " + cantidadMayores);
    }
}