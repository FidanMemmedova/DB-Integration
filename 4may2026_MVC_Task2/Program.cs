using _4may2026_MVC_Task2.DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileSystemGlobbing.Internal.Patterns;
//1.database elaqelendirmek ucun nudget package managerden bezi paketler yuklenmelidir:(entityframework)
//1)tools      2)design     3)sqlserver
//2.DB ile elaqelendirmek ucun DAL(Data Access Layer) folderi aciriq, ve daxilinde proyektin adina uygun
//FitnessDbContext.cs filei yaradiriq;
//3.Program.cs de beyan edirem ki, men hansi DB ile ishleyirem(mssql), DB filem hansidir
//(FitnessDbContext) ve db in unvani nedir.
//4.DB ile elaqelenecek section ucun Models folderinde muvafiq adda class yaradilir 
//ve uygun propertyler yazilir;
//5.DBa gondermek olur context.cs filemizd prop kimi gonderilir
//(public DBSet<Product> products {get;set;})
//6.Migration commands (add-migration comment, update-database)
//7.Uygun Controllerde private prop kimi _contexti constructorda encap. etdik;
//8.UI a oturmek ucun Index actionunda DBa sorgu gonderib datalari liste cevirdik;
//9.Cevrilmis list tipinda olan datani View(data) icinde oturduk;
//10.Uygun viewda onu @model List<TableName> qebul edilib foreache saliriq








var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<FitnessDbContext>(options =>
{
    options.UseSqlServer("Server=DESKTOP-SMGVT3T;Database=FitnessDB;Trusted_Connection=True;TrustServerCertificate=True");
});
var app = builder.Build();
app.UseStaticFiles();

    app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}"
    );
app.Run();
