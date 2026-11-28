using AspNetRazorPagesBasics.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Register services (Dependency Injection)
builder.Services.AddRazorPages();
builder.Services.AddSingleton<StudentService>();   // one shared in-memory list for the whole app

var app = builder.Build();

// 2. Configure the HTTP request pipeline (middleware)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();   // serves files from wwwroot
app.UseRouting();

app.MapRazorPages();    // maps every .cshtml page that has an @page directive

app.Run();
