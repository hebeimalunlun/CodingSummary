using System;
using System.Collections.Generic;
using System.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEFInConsole
{
    [Export]
    internal class App
    {
        [Import]
        public IService Service { get; set; }
        public void Run()
        {
            var a = 10;
            var b = 20;
            var c = Service.Add(a, b);
            Console.WriteLine($"a={a}, b={b}, sum={c}");
            Console.ReadLine();
        }
    }
}
