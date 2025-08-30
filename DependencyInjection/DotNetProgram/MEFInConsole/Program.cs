// See https://aka.ms/new-console-template for more information
using MEFInConsole;
using System.Composition.Hosting;

Console.WriteLine("Hello, World!");

var configuration = new ContainerConfiguration()
    .WithAssembly(typeof(App).Assembly);

using (var container = configuration.CreateContainer())
{
    var app = container.GetExport<App>();
    app.Run();
}