using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using App3A.HolaMundo;
using App3A.Cafeteria;
using App3A.Login;
using App3A.Maquina_Expendedora;

namespace App3A
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run( new frmMaquinaExpendedora() );
        }
    }
}
