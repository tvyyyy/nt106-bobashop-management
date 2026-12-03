   using BobaShop.Persistence.Context;
   using Microsoft.EntityFrameworkCore;
   using Microsoft.Extensions.DependencyInjection;

   namespace BobaShop.Persistence;

   public static class DependencyInjection
   {
       public static IServiceCollection AddPersistence(this IServiceCollection services, string connectionString)
       {
           services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));
           services.AddScoped<BobaShop.Application.Interfaces.IUserRepository, Repositories.UserRepository>();
           services.AddScoped<BobaShop.Application.Interfaces.IUnitOfWork, Repositories.UnitOfWork>();
           services.AddScoped<BobaShop.Application.Interfaces.IMenuRepository, Repositories.MenuRepository>();
           services.AddScoped<BobaShop.Application.Interfaces.IOrderRepository, Repositories.OrderRepository>();
           return services;
       }
   }
