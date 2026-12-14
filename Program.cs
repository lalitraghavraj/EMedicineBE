using EMedicineBE.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// CSRF protection: every POST/PUT/DELETE on a controller must carry a valid antiforgery token.
// GET/HEAD/OPTIONS are skipped. Use [IgnoreAntiforgeryToken] on an action that must not be checked.
// AddControllersWithViews (not AddControllers) is required: the filter's implementation is registered
// with MVC's view features. With plain AddControllers, every request fails with a 500 error.
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-XSRF-TOKEN";                   // clients send the token in this header
    options.Cookie.Name = "EMed.Antiforgery";              // HttpOnly cookie the token is checked against
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

// Typed HttpClient for the supplier API: IHttpClientFactory pools the connections,
// and the standard resilience handler adds rate limiting, timeouts, retry and a circuit breaker.
builder.Services.AddHttpClient<ISupplierClient, SupplierClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["SupplierApi:BaseUrl"]
        ?? throw new InvalidOperationException("SupplierApi:BaseUrl is missing in appsettings.json"));
})
.AddStandardResilienceHandler(options =>
{
    options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(3);        // each try
    options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(10);  // all tries together
    options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(30);
    options.Retry.DisableForUnsafeHttpMethods();                     // never retry POST/PUT/PATCH/DELETE
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "WebApi v1");
        // Swagger "Try it out": copy the XSRF-TOKEN cookie into the X-XSRF-TOKEN header automatically.
        // Call GET /api/antiforgery/token once first.
        options.UseRequestInterceptor(
            "(req) => { const m = document.cookie.match(/(?:^|; )XSRF-TOKEN=([^;]*)/); " +
            "if (m) req.headers['X-XSRF-TOKEN'] = decodeURIComponent(m[1]); return req; }");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Clients call this once (on app start) to get a token.
// The response sets two cookies:
//   EMed.Antiforgery - HttpOnly, checked by the server
//   XSRF-TOKEN       - readable by JavaScript, so the client can copy it into the X-XSRF-TOKEN header
app.MapGet("/api/antiforgery/token", (IAntiforgery antiforgery, HttpContext context) =>
{
    var tokens = antiforgery.GetAndStoreTokens(context);
    context.Response.Cookies.Append("XSRF-TOKEN", tokens.RequestToken!, new CookieOptions
    {
        HttpOnly = false,
        Secure = true,
        SameSite = SameSiteMode.Strict,
    });
    return Results.NoContent();
});

app.MapControllers();

app.Run();
