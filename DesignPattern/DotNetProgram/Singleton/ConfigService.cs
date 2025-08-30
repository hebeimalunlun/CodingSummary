using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singleton
{
    public class ConfigService
    {
        private static int _createdCount = 0;
        private static ConfigService _configService;
        private static readonly object _lock = new object();
        private ConfigService()
        {
            _createdCount++;
            Console.WriteLine($"ConfigService is created. _createdCount={ _createdCount}");
        }
        public string GetConfig()
        {
            return "my config";
        }
        public static ConfigService Instance
        {
            get
            {
                if(_configService == null)
                {
                    lock(_lock)
                    {
                        if(_configService==null)
                        {
                            _configService = new ConfigService();
                            int a = int.MinValue;
                        }
                    }
                }
                return _configService;
            }
        }
    }
}
