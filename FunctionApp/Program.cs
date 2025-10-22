using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

var host = new HostBuilder()
    .ConfigureAppConfiguration(builder =>
    {
        // Build a temporary configuration to read the "Values" section from local.settings.json
        var tempConfig = new ConfigurationBuilder()
            .AddJsonFile("local.settings.json", optional: true, reloadOnChange: true)
            .Build();

        // Add only the "Values" section to the main configuration
        var valuesSection = tempConfig.GetSection("Values");
        builder.AddConfiguration(valuesSection);
    })
    .ConfigureFunctionsWorkerDefaults()
    .Build();

host.Run();
