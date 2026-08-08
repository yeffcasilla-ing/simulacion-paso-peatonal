using System;
using System.Windows.Forms;

namespace PASO_PEATONAL
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Configurar el estilo visual y compatibilidad de texto de la aplicación
            ApplicationConfiguration.Initialize();
            
            // Iniciar la ejecución con el formulario principal
            Application.Run(new FormPrincipal());
        }
    }
}
