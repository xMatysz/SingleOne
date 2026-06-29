using System.Globalization;
using Microsoft.AspNetCore.Localization;
using SingleOne.Web.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddLocalization();

var app = builder.Build();

var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("en-US")
    .AddSupportedCultures("en-US", "pl-PL")
    .AddSupportedUICultures("en-US", "pl-PL");

localizationOptions.RequestCultureProviders = new List<IRequestCultureProvider>
{
    new CookieRequestCultureProvider()
};

app.UseRequestLocalization(localizationOptions);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// app.MapGet("/culture/{culture}", (string culture, HttpContext context) =>
// {
//     var cultures = new[] { "en-US", "pl-PL" };
//
//     if (!cultures.Contains(culture))
//         return Results.BadRequest("Unsupported culture");
//
//     var cookie = CookieRequestCultureProvider.MakeCookieValue(
//         new RequestCulture(culture));
//
//     context.Response.Cookies.Append(
//         CookieRequestCultureProvider.DefaultCookieName,
//         cookie,
//         new CookieOptions
//         {
//             Expires = DateTimeOffset.UtcNow.AddYears(1),
//             IsEssential = true,
//             Path = "/"
//         });
//
//     return Results.LocalRedirect("/");
// });

app.MapGet("/culture/{culture}", (string culture, HttpContext context) =>
{
    var cookie = CookieRequestCultureProvider.MakeCookieValue(
        new RequestCulture(culture));

    context.Response.Cookies.Append(
        CookieRequestCultureProvider.DefaultCookieName,
        cookie);

    return Results.LocalRedirect("/");
});

app.Run();
