// See https://aka.ms/new-console-template for more information
using Singleton;

Console.WriteLine("Hello, World!");
Parallel.For(0, 100, i =>
{
    var config = ConfigService.Instance;
    Console.WriteLine(config.GetHashCode());
});
