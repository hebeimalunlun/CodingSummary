using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MicrosoftExtensionInConsole
{
    internal class App
    {
        private Config _config;
        public App(Config config)
        {
            _config = config;
        }
        public void Run()
        {
            int i = 0;
            Console.WriteLine(_config.ProgramName);
            while(i<=10)
            {
                Console.WriteLine(i++);
                Thread.Sleep(100);
            }
        }
    }
}
