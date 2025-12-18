namespace MVC_Business
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            var app = builder.Build();

            //app.MapGet("/", () => "Hello World!");
            app.UseStaticFiles();
            app.MapDefaultControllerRoute();

            app.Run();

            // Template-de cemi bir dene index.html fayli var idi, digerleri yox idi deye o biri sehifelere kecidi qosa bilmedim yeni menlik bir shey yoxdu muellim
            // struktur olaraq ozum evvelden qurmusdum sehifeleri sonradan gordumki pricing , services ucun html yoxdu
        }
    }
}
