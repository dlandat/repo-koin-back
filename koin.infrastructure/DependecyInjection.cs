using expertia.lib.data.nosql.mongodb;
using expertia.lib.data.nosql.mongodb.domain.Models;
using koin.application.Contracts;
using koin.domain.Entities;
using koin.domain.Entities.Mongo;
using koin.domain.Helpers;
using koin.infrastructure.koin;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace koin.infrastructure   
{
    public static class DependecyInjection
    {
        public static IHttpClientBuilder addKoin(this IServiceCollection services)  
        {
            Env1ronment env = new Env1ronment();
            env.ApplicationName = Env1ronmentHelper.API_NAME;
            env.Value = Env1ronmentHelper.ASPNETCORE_ENVIRONMENT;
            var env1ronment = env;

            using var mongoConnection = new MongoConnection(new CE_MongoDbSettings(true))
            {
                UseLockWhenRegisterMapping = true
            };

            var settings = SettingsHelper.GetServiceSettings<CC_EndpointApiBaseEnvironment>(mongoConnection, "monnet_api", "conf_endpoints", env1ronment.Value, "TravelCTokenService");

            var result = services.AddHttpClient<IApiKoinService, ApiKoinService>(client =>
            {
                client.BaseAddress = new Uri(settings.UrlBase);
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                client.DefaultRequestHeaders.Clear();
            });
            return result;
        }
        public static IServiceCollection addExternalServices(this IServiceCollection services)
        {
            services.addKoin();
            return services;
        }
    }
}
