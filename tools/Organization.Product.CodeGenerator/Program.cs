using Microsoft.Extensions.Configuration;

using PANiXiDA.Core.Backend.CodeGenerator;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();

await BackendCodeGenerator.GenerateAsync(configuration);
