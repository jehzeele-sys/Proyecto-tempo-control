// Jehzeel Jazer Estevez Rivera
// Matricula: 100722957
// TempoControl - Capa de Presentación (UI)
// Utilidades de Consola: ConsoleHelper

namespace TempoControl.UI
{
    public static class ConsoleHelper
    {
        public static void MostrarTitulo(string titulo)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════╗");
            Console.WriteLine($"║  {titulo.PadRight(44)}║");
            Console.WriteLine("╚══════════════════════════════════════════════╝");
            Console.ResetColor();
        }

        public static void MostrarMensajeExito(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  ✔ {mensaje}");
            Console.ResetColor();
        }

        public static void MostrarMensajeError(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n  ✘ ERROR: {mensaje}");
            Console.ResetColor();
        }

        public static void MostrarMensajeInfo(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n  ℹ {mensaje}");
            Console.ResetColor();
        }

        public static void MostrarSeparador()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  ──────────────────────────────────────────────");
            Console.ResetColor();
        }

        public static void EsperarTecla()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n  Presione cualquier tecla para continuar...");
            Console.ResetColor();
            Console.ReadKey();
        }

        public static string LeerTexto(string etiqueta)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"  {etiqueta}: ");
            Console.ResetColor();
            return Console.ReadLine() ?? string.Empty;
        }

        public static int LeerEntero(string etiqueta)
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"  {etiqueta}: ");
                Console.ResetColor();
                string entrada = Console.ReadLine() ?? string.Empty;
                if (int.TryParse(entrada, out int resultado))
                    return resultado;
                MostrarMensajeError("Debe ingresar un número entero válido.");
            }
        }
    }
}