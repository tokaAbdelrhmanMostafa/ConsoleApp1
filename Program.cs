using System;

using System.Runtime.InteropServices;


namespace ConsoleApp1
{
   class Program
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]

        public static extern int SystemParametersInfo(
            uint action , uint uparam , string vparam , uint winIni
            );
        public static readonly uint SPI_SETDESKWALLPAPER = 0x14;
        public static readonly uint SPIF_UPDATEINIFILE = 0x01;
        public static readonly uint SPIF_SENDCHANGE = 0x02;

        static void Main(string[] args)
        {
            string wallpaterPath = @"D:\Pics\NewPic.jpg";
            SetWallpaper(wallpaterPath);
        }
        public static void SetWallpaper(string wallpaterPath)
        {
            SystemParametersInfo(SPI_SETDESKWALLPAPER, 0, wallpaterPath, SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);
            Console.WriteLine("Wallpaper changed successfully!");
        }
    }
}
