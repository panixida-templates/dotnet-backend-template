using PANiXiDA.Core.Backend.CodeGenerator;

var files = await BackendCodeGenerator.GenerateAsync(
    Directory.GetCurrentDirectory(),
    "tools/Organization.Product.CodeGenerator/appsettings.json");

foreach (var file in files)
{
    Console.WriteLine($"{file.Action}: {file.Path}");
}

Console.WriteLine($"Processed {files.Count} CRUD files.");
