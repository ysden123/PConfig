using Microsoft.Extensions.Configuration;

namespace PConfig
{
    internal class IniConfiguration
    {
        private readonly IConfiguration _configuration;

        public IniConfiguration()
        {
            IConfigurationBuilder builder = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "Data"))
                .AddIniFile("appsettings.ini");

            _configuration = builder.Build();

            foreach ((string key, string? value) in _configuration.AsEnumerable().Where(t => t.Value is not null).OrderBy(x => x.Key))
            {
                Console.WriteLine($"{key}={value}");
            }

            Console.WriteLine("");
            Console.WriteLine("Logging:LogLevel:Default");
            string? defaultValue = _configuration["Logging:LogLevel:Default"];
            Console.WriteLine($"Default Log Level: {defaultValue}");

            Console.WriteLine("");
            Console.WriteLine("TransientFaultHandlingOptions");
            _configuration.GetSection("TransientFaultHandlingOptions").GetChildren().ToList().ForEach(option =>
            {
                Console.WriteLine($"{option.Key}={option.Value}");
            });
        }
    }
}
