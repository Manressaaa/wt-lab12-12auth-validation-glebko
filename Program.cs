using Microsoft.EntityFrameworkCore;
using wt_lab12_12auth_validation_glebko.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Р”РѕР±Р°РІР»СЏРµРј Razor Pages
builder.Services.AddRazorPages();
builder.Services.AddSession();

// 2. РќР°СЃС‚СЂРѕР№РєР° СЃС‚СЂРѕРєРё РїРѕРґРєР»СЋС‡РµРЅРёСЏ (Р‘Р”)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
if (!string.IsNullOrWhiteSpace(databaseUrl))
{
    if (databaseUrl.StartsWith("postgres://") || databaseUrl.StartsWith("postgresql://"))
    {
        var uri = new Uri(databaseUrl);
        var userInfo = uri.UserInfo.Split(':');
        var dbPort = uri.Port > 0 ? uri.Port : 5432; // РСЃРїРѕР»СЊР·СѓРµРј dbPort, С‡С‚РѕР±С‹ РЅРµ РєРѕРЅС„Р»РёРєС‚РѕРІР°С‚СЊ СЃ РїРѕСЂС‚РѕРј РїСЂРёР»РѕР¶РµРЅРёСЏ
        connectionString = $"Host={uri.Host};Port={dbPort};Database={uri.AbsolutePath.TrimStart('/')};Username={userInfo[0]};Password={userInfo[1]};SSL Mode=Require;Trust Server Certificate=true";
    }
    else
    {
        connectionString = databaseUrl;
    }
}

// 3. Р РµРіРёСЃС‚СЂР°С†РёСЏ DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// 4. РђРІС‚РѕРјР°С‚РёС‡РµСЃРєРѕРµ РїСЂРёРјРµРЅРµРЅРёРµ РјРёРіСЂР°С†РёР№ РїСЂРё Р·Р°РїСѓСЃРєРµ
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// 5. РљРѕРЅРІРµР№РµСЂ РѕР±СЂР°Р±РѕС‚РєРё Р·Р°РїСЂРѕСЃРѕРІ
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();

app.UseAuthorization();
app.MapRazorPages();

// 6. Р—Р°РїСѓСЃРє РїСЂРёР»РѕР¶РµРЅРёСЏ
var appPort = Environment.GetEnvironmentVariable("PORT") ?? "10000"; // appPort, С‡С‚РѕР±С‹ РЅРµ РєРѕРЅС„Р»РёРєС‚РѕРІР°С‚СЊ
app.Run($"http://0.0.0.0:{appPort}");
