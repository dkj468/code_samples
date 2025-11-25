using DemoBlazor.Client;
using DemoBlazor.Components;
using Microsoft.AspNetCore.StaticFiles;
using static System.Net.Mime.MediaTypeNames;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddSingleton<ICifFileClient, CifFileClient>();
builder.Services.AddSingleton<IFileClient, FileClient>();

var app = builder.Build();

// Ensure static files are served (wwwroot)
var provider = new FileExtensionContentTypeProvider();
provider.Mappings[".cif"] = "application/octet-stream"; // map .cif
app.UseStaticFiles(new StaticFileOptions { ContentTypeProvider = provider });

// Download endpoint to stream files from wwwroot/uploads
app.MapGet("/download/{fileName}", async (string fileName, IWebHostEnvironment env) =>
{
    // sanitize filename to prevent path traversal
    var safeName = Path.GetFileName(fileName);
    if (string.IsNullOrEmpty(safeName))
        return Results.BadRequest();

    var uploads = Path.Combine(env.WebRootPath, "uploads");
    var filePath = Path.Combine(uploads, safeName);

    if (!File.Exists(filePath))
        return Results.NotFound();

    var contentType = provider.TryGetContentType(filePath, out var ct) ? ct : "application/octet-stream";
    var stream = File.OpenRead(filePath);
    return Results.File(stream, contentType, fileDownloadName: safeName);
});

// Preview endpoint to stream files inline (no Content-Disposition header)
app.MapGet("/preview/{fileName}", async (string fileName, IWebHostEnvironment env) =>
{
    var safeName = Path.GetFileName(fileName);
    if (string.IsNullOrEmpty(safeName))
        return Results.BadRequest();

    var uploads = Path.Combine(env.WebRootPath, "uploads");
    var filePath = Path.Combine(uploads, safeName);

    if (!File.Exists(filePath))
        return Results.NotFound();
    var ext = Path.GetExtension(filePath);
    var contentType = string.Equals(ext, ".cif", StringComparison.OrdinalIgnoreCase)
        ? "text/plain"
        : (provider.TryGetContentType(filePath, out var ct) ? ct : "application/octet-stream");
    var stream = File.OpenRead(filePath);
    // No fileDownloadName -> browser will render inline when it can
    return Results.File(stream, contentType);
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
