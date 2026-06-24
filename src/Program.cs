var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Content($"""
    <!DOCTYPE html>
    <html>
      <head><title>Hello World</title></head>
      <body style="font-family:sans-serif;text-align:center;padding:60px;">
        <h1>🌍 Hello, World!</h1>
        <p>Served by pod: <strong>{Environment.MachineName}</strong></p>
        <p>Time: {DateTime.UtcNow:O}</p>
      </body>
    </html>
    """, "text/html"));

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
