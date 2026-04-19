// Jehzeel Jazer Estevez Rivera
// Matricula: 100722957
// TempoControl - Punto de Entrada de la Aplicación
// Program.cs — Composición manual de capas

using TempoControl.BLL;
using TempoControl.DAL.Repositories;
using TempoControl.UI;

IEmpleadoRepository        empleadoRepo = new EmpleadoRepository();
IRegistroFichajeRepository fichajeRepo  = new RegistroFichajeRepository();

EmpleadoService empleadoService = new EmpleadoService(empleadoRepo);
FichajeService  fichajeService  = new FichajeService(fichajeRepo, empleadoRepo);

GestionEmpleadosMenu gestionMenu = new GestionEmpleadosMenu(empleadoService);
FichajeMenu          fichajeMenu = new FichajeMenu(fichajeService, empleadoService);

bool salir = false;
while (!salir)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("╔══════════════════════════════════════════════╗");
    Console.WriteLine("║      TEMPOCONTROL - Innovatech S.R.L.        ║");
    Console.WriteLine("║   Sistema de Gestión de Fichaje Laboral      ║");
    Console.WriteLine("╚══════════════════════════════════════════════╝");
    Console.ResetColor();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine($"  {DateTime.Now:dddd, dd 'de' MMMM 'de' yyyy  HH:mm}");
    Console.ResetColor();
    Console.WriteLine();
    Console.WriteLine("  [1] Gestión de Empleados");
    Console.WriteLine("  [2] Registro de Fichaje (Ponchado)");
    Console.WriteLine("  [0] Salir del sistema");
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("  ──────────────────────────────────────────────");
    Console.ResetColor();
    Console.Write("  Seleccione una opción: ");

    string opcion = Console.ReadLine() ?? string.Empty;
    switch (opcion)
    {
        case "1": gestionMenu.Mostrar(); break;
        case "2": fichajeMenu.Mostrar(); break;
        case "0":
            salir = true;
        
          Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n  TempoControl cerrado. ¡Hasta luego!\n");
            Console.ResetColor();
            break;
        default:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n  ✘ Opción no válida. Intente de nuevo.");
            Console.ResetColor();
            System.Threading.Thread.Sleep(1200);
            break;
    }
}