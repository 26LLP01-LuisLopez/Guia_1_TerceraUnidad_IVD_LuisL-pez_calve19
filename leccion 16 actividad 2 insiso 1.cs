internal class Program
{
    private static int indice;

    private static void Main(string[] args)
    {
        int indice, cantidadMayoresEdad;
        int[] edadesPersonas = new int[7];
        cantidadMayoresEdad = 0;
        for (indice = 0; indice < 7; indice++) 
        {
            Console.WriteLine("ingrese la edad de la persona " + (indice + 1) + ":");
            edadesPersonas[indice] = int.Parse(Console.ReadLine());
             if (edadesPersonas[indice] >= 18) 
            {
                cantidadMayoresEdad++;
        }
    }
        Console.WriteLine("cantidad de personas mayores de edad:" + cantidadMayoresEdad);

}
}
