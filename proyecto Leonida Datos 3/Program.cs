using System;
using System.Windows.Forms;
using ProyectoLeonida.UI;

namespace ProyectoLeonida
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormPortada());
        }
    }
}
