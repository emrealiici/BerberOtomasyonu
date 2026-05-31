using System;
using System.Windows.Forms;

namespace BerberOtomasyonu
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new AnaForm()); // Görsel penceremizi çalıştırır
        }
    }
}