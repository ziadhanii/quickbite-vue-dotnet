var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDependencies(builder.Configuration);

var app = builder.Build();

await app.MigrateDatabaseAsync();
await app.SeedIdentityAsync();

app.UseExceptionHandler();

app.UseSwaggerDocs();

app.UseScalarDocs();

app.UseDefaultFiles();

app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();

