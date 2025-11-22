using Dashboard.API.Utilities.DBSeeder;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace Dashboard.API.DataAccess
{
    public static class AppConfiguration
    {
        public static void RegisterConfig(this IServiceCollection services) 
        {
            services.AddTransient<IEmailSender, EmailSender>();

            services.AddScoped<IDbInitializer, DbInitializer>();

            //Repository
            services.AddScoped<IRepository<Category>, Repository<Category>>();
            services.AddScoped<IRepository<Cinema>, Repository<Cinema>>();
            services.AddScoped<IRepository<Movie>, Repository<Movie>>();
            services.AddScoped<IRepository<Actor>, Repository<Actor>>();
            services.AddScoped<IRepository<Cart>, Repository<Cart>>();
            services.AddScoped<IMovieSubImagesRepository, MovieSubImagesRepository>();
            services.AddScoped<IRepository<ApplicationUserOTP>, Repository<ApplicationUserOTP>>();
        }
    }
}
