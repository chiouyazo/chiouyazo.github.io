using BlazorStatic;
using Homepage;
using Homepage.Services;
using ShadCn.Blazor.Components;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseStaticWebAssets();

builder.Services.AddRazorComponents();
builder.Services.AddShadCnBlazorComponents();
builder.Services.AddSingleton<ProfileService>();
builder.Services.AddBlazorStaticService(opt =>
    opt.PagesToGenerate.Add(new PageToGenerate("/not-found", "404.html"))
);

var app = builder.Build();

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>();

app.UseBlazorStaticGenerator(shutdownApp: !app.Environment.IsDevelopment());

app.Run();
