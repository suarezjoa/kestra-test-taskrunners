using System;

namespace SimpleTaskRunner
{
    class Program
    {
        static void Main(string[] args)
        {
            // Leer el nombre desde las variables de entorno
            string? nombre = Environment.GetEnvironmentVariable("NOMBRE");
            
            // Verificar si la variable existe
            if (string.IsNullOrEmpty(nombre))
            {
                Console.WriteLine("Error: No se encontró la variable de entorno 'NOMBRE'");
                Console.WriteLine("Ejemplo de uso:");
                Console.WriteLine("  Windows: set NOMBRE=Juan && dotnet run");
                Console.WriteLine("  Linux/Mac: NOMBRE=Juan dotnet run");
                Environment.Exit(1);
            }
            
            // Mostrar el mensaje
            Console.WriteLine($"Hola {nombre}");
        }
    }
}