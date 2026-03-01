// ---------------------------------------------------------------------------------- 
// Copyright (c) The Standard Organization, a coalition of the Good-Hearted Engineers 
// ----------------------------------------------------------------------------------

using EventHighwayDemo.Brokers.Events;
using EventHighwayDemo.Brokers.Storages;
using EventHighwayDemo.Services.EventAddresses.V1;
using EventHighwayDemo.Services.EventListeners.V1;
using EventHighwayDemo.Services.Events.V1;
using EventHighwayDemo.Services.Students;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace EventHighwayDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers();
            //builder.Services.AddOpenApi();
            RegisterBrokers(builder);
            RegisterServices(builder);
            var webApplication = builder.Build();

            if (webApplication.Environment.IsDevelopment())
            {
                //webApplication.MapOpenApi();
            }

            webApplication.UseHttpsRedirection();
            webApplication.UseAuthorization();
            webApplication.MapControllers();
            webApplication.Run();
        }

        private static void RegisterBrokers(WebApplicationBuilder builder)
        {
            builder.Services.AddTransient<IEventBroker, EventBroker>();
            builder.Services.AddTransient<IStorageBroker, StorageBroker>();
        }

        private static void RegisterServices(WebApplicationBuilder builder)
        {
            builder.Services.AddTransient<IEventAddressV1Service, EventAddressV1Service>();
            builder.Services.AddTransient<IEventListenerV1Service, EventListenerV1Service>();
            builder.Services.AddTransient<IEventV1Service, EventV1Service>();
            builder.Services.AddTransient<IStudentService, StudentService>();
        }
    }
}
