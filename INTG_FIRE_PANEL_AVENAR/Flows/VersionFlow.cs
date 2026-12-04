using System;
using System.Reflection;

namespace INTG_FIRE_PANEL_AVENAR.Flows
{
    /// <summary>
    /// Modo --version: muestra la versión del ejecutable y las notas de la release.
    /// La versión sale de AssemblyInformationalVersion (Properties\AssemblyInfo.cs).
    /// </summary>
    internal class VersionFlow
    {
        private const string ReleaseDate = "2026-12-03";

        private static readonly string[] ReleaseNotes =
        {
            "Monitoreo: estados del panel Bosch Avenar hacia SecurOS y comandos de SecurOS hacia el panel (OPC DA <-> UInP/IIDK).",
            "--initial-setup: descubre el servidor OPC, genera OPCTree.json, DDI, DBI e .integration.json, los despliega en SecurOS y crea los objetos.",
            "--create-securos-objects: crea en SecurOS los objetos de OPCTree.json sin releer el panel.",
            "--test: envía CREATE/UPDATE/DELETE_OBJECT a mano y aplica el último OPCTree.changes.json.",
            "INTEGRATION RESET: reconecta al servidor OPC, reinicia el grupo, relee el árbol, aplica en SecurOS solo las diferencias y responde el RESET.",
            "Ids de grupo estables (opc_group_ids.json): agregar o quitar un grupo no cambia los ids de los demás objetos.",
            "Credenciales DCOM opcionales para un servidor OPC remoto y ruta configurable de iidk.dll.",
            "Cada línea de la consola empieza con la fecha y hora.",
            "Configuración: securos_port pasa a llamarse securos_uinp_port y output_base_dir apunta a la carpeta de instalación.",
            "--version: muestra la versión y estas notas."
        };

        public void Run()
        {
            PrintHeader();
            PrintReleaseNotes();
        }

        private static void PrintHeader()
        {
            Console.WriteLine($"INTG_FIRE_PANEL_AVENAR versión {ResolveVersion()} ({ReleaseDate})");
            Console.WriteLine("Integración Bosch Avenar (OPC DA) <-> ISS SecurOS (UInP/IIDK)");
        }

        private static void PrintReleaseNotes()
        {
            Console.WriteLine();
            Console.WriteLine("Notas de la versión:");
            foreach (var note in ReleaseNotes)
                Console.WriteLine($"  - {note}");
        }

        private static string ResolveVersion()
        {
            var assembly      = Assembly.GetExecutingAssembly();
            var informational = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
            return informational?.InformationalVersion ?? assembly.GetName().Version.ToString();
        }
    }
}
