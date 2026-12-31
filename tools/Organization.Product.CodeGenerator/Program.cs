using PANiXiDA.Core.Backend.CodeGenerator;

await BackendCodeGenerator.GenerateAsync(
    Directory.GetCurrentDirectory(),
    "tools/Organization.Product.CodeGenerator/appsettings.json");
