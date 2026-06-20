using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using  _2526_2221050479_BaiThi.Data;



var builder = WebApplication.CreateBuilder(args);


//kết nối csdl
builder.Services.AddDbContext<LeThiMaiDb>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));










//epplus 
ExcelPackage.License.SetNonCommercialPersonal("Le Mai");

// Add services to the container.
builder.Services.AddControllersWithViews();
var app = builder.Build();

// dùng bogus



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
