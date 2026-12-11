using AOC26;
using AOC26.Infra;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using Spectre.Console.Cli;

var services = new ServiceCollection();

foreach (var solver in typeof(ISolver).Assembly.GetTypes()
             .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(ISolver).IsAssignableFrom(t)))
    services.AddScoped(typeof(ISolver), solver);

var registrar = new TypeRegistrar(services);

var app = new CommandApp<Runner>(registrar);

app.Configure(c =>
{
    c.SetExceptionHandler((ex, _) =>
    {
        AnsiConsole.WriteException(ex, ExceptionFormats.ShortenEverything);
        return -1;
    });
});

return app.Run(args);