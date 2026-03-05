using Application.Interfaces;
using Application.Services;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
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

        // DB
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(
                "Server=LAPTOP-ENCSJGJA;Database=FinalAssignment_Hotel_2123110406;Trusted_Connection=True;TrustServerCertificate=True"
            );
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
