using System;
using System.Collections.Generic;
using System.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEFInConsole
{
    public interface IService
    {
        public int Add(int a, int b);
    }
    [Export(typeof(IService))]
    internal class Service : IService
    {
        public int Add(int a, int b)
        {
            return a + b;
        }
    }
}
