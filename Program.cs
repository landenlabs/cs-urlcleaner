using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace UrlCleaner
{
    static class Program
    {
        /// <summary>
        /// URL cleaner program entry ponit.
        /// 
        /// Author: Dennis Lang - 2011
        /// https://landenlabs.com/
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new UrlCleaner());
        }
    }
}
