using System;
using System.Windows.Forms;
using TiendaRopa.Forms;

namespace TiendaRopa
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmMenuPrincipal());
        }
    }
}