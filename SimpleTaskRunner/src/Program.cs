using System;

namespace SimpleTaskRunner
{
    public class TaskRunner
    {
        // Método para mostrar hora una sola vez
        public void ShowTimeOnce()
        {
            Console.WriteLine("🚀 Iniciando Simple Task Runner");
            Console.WriteLine();
            
            ShowCurrentTime();
            
            Console.WriteLine();
            Console.WriteLine("✅ Proceso terminado");
        }

        private void ShowCurrentTime()
        {
            var now = DateTime.Now;
            var timeString = now.ToString("HH:mm:ss");
            var dateString = now.ToString("dd/MM/yyyy");
            
            Console.WriteLine($"📅 Fecha: {dateString}");
            Console.WriteLine($"⏰ Hora:  {timeString}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var taskRunner = new TaskRunner();
            
            // Ejecutar una sola vez y terminar
            taskRunner.ShowTimeOnce();
        }
    }
}