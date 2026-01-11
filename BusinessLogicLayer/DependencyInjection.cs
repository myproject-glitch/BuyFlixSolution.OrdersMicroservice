using BusinessLogicLayer.ServiceContracts;
using BusinessLogicLayer.Validators;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using BusinessLogicLayer.Services;


namespace BusinessLogicLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogicLayer(
       this IServiceCollection services,
       IConfiguration configuration)
        {
            services.AddAutoMapper(typeof(OrderAddRequestValidator).Assembly);
            services.AddValidatorsFromAssemblyContaining<OrderAddRequestValidator>();
            services.AddScoped<IOrdersService, OrdersService>();
            return services;
        }
    }
}
