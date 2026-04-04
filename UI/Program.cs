using Application.Interfaces;
using Application.Services;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UI;

namespace FinalAssignment_2123110406_HoangDucHuu;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        System.Windows.Forms.Application.EnableVisualStyles();
        System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

        var services = new ServiceCollection();

        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var connectionString = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Thiếu ConnectionStrings:DefaultConnection trong appsettings.json");

        // DB
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        // UoW
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Services
        services.AddScoped<AuthService>();
        services.AddScoped<DashboardService>();
        services.AddScoped<RoomTypeService>();
        services.AddScoped<RoomService>();
        services.AddScoped<CustomerService>();
        services.AddScoped<HotelServiceService>();
        services.AddScoped<BookingManager>();
        services.AddScoped<BookingServiceItemService>();
        services.AddScoped<InvoiceService>();

        // Forms
        services.AddScoped<F_Login>();
        services.AddScoped<MainMDIForm>();
        services.AddScoped<F_Dashboard>();
        services.AddScoped<F_ChangePassword>();
        services.AddScoped<F_RoomType>();
        services.AddScoped<F_Room>();
        services.AddScoped<F_Customer>();
        services.AddScoped<F_Service>();
        services.AddScoped<F_Booking>();
        services.AddScoped<F_Invoice>();

        var root = services.BuildServiceProvider();

        // Seed admin
        using (var scope = root.CreateScope())
        {
            var auth = scope.ServiceProvider.GetRequiredService<AuthService>();
            auth.KhoiTaoTaiKhoanMacDinhAsync().Wait();
        }

        // =========================
        // RUN LOOP: login -> main -> logout -> login ...
        // =========================
        while (true)
        {
            using var loginScope = root.CreateScope();
            var login = loginScope.ServiceProvider.GetRequiredService<F_Login>();

            if (login.ShowDialog() != DialogResult.OK)
                break; // user bấm thoát ở login

            // Mở main trong scope riêng
            using var mainScope = root.CreateScope();
            var main = mainScope.ServiceProvider.GetRequiredService<MainMDIForm>();

            var result = main.ShowDialog();

            // Nếu logout => Retry => quay lại login
            if (result == DialogResult.Retry)
                continue;

            // Đóng main bình thường => thoát app
            break;
        }
    }
}
