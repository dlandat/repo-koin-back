using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using expertia.lib.core.domain.Models.RQ;

using expertia.lib.data.nosql.mongodb.Interfaces;
using koin.domain.Entities.Mongo;

namespace koin.domain.Helpers   
{
    public static class SettingsHelper
    {
        // =============================
        // metodos estaticos

        #region Metodos Estaticos

        public static TBaseEnvironment? GetEnvironmentSettings<TBaseEnvironment>(this object settings,
                                                                                 string environment)
            where TBaseEnvironment : class
        {
            if ((settings is null) || string.IsNullOrWhiteSpace(environment))
                return null;

            var environmentSettings = settings.GetType().GetProperty(environment);

            if (environmentSettings is null)
                return null;

            var value = environmentSettings.GetValue(settings);

            if (value is not null)
                return (TBaseEnvironment) value;

            return null;
        }

        public static TSettings? GetSettings<TSettings>(this IMongoConnection mongoConnection,
                                                        string databaseName,
                                                        string collectionName,
                                                        string environment,
                                                        string endpointName)
            where TSettings : class
        {
            Expression<Func<CC_SettingsAllEnviroments<TSettings>, bool>>[] filter =
            {
                e => (e.Name.Trim().ToLower() == endpointName.Trim().ToLower())
            };

            var callers = mongoConnection.GetAll(databaseName, collectionName, filter);

            return GetEnvironmentSettings<TSettings>(callers.First(), environment);
        }

        public static TCallerEnvironment? GetCaller<TCallerEnvironment>(this IMongoConnection mongoConnection,
                                                                        string environment,
                                                                        string endpointName,
                                                                        CE_RequestCaller requestCaller)
            where TCallerEnvironment : class
        {
            Expression<Func<CC_CallerAllEnviroments<TCallerEnvironment>, bool>>[] filter =
            {
                e => (e.Name.Trim().ToLower() == endpointName.Trim().ToLower())
                    && (e.Caller.Company.Trim().ToLower() == requestCaller.Company.Trim().ToLower())
                        && (e.Caller.Application.Trim().ToLower() == requestCaller.Application.Trim().ToLower())
            };

            var callers = mongoConnection.GetAll("motores_api", "endpoints_values_caller", filter);

            return GetEnvironmentSettings<TCallerEnvironment>(callers.First(), environment);
        }

        public static TEndpointApiEnvironment? GetEndpoint<TEndpointApiEnvironment>(this IMongoConnection mongoConnection,
                                                                                    string databaseName,
                                                                                    string collectionName,
                                                                                    string environment,
                                                                                    string name)
            where TEndpointApiEnvironment : class
        {
            Expression<Func<CC_EndpointApiAllEnviroments<TEndpointApiEnvironment>, bool>>[] filter =
            {
                e => (e.BaseSettings.Name.Trim().ToLower() == name.Trim().ToLower())
            };

            var endpoints = mongoConnection.GetAll(databaseName, collectionName, filter);

            return GetEnvironmentSettings<TEndpointApiEnvironment>(endpoints.First(), environment);
        }

        public static TSettingsEndpoint GetServiceSettings<TSettingsEndpoint>(IMongoConnection mongoConnection,
                                                                              string databaseName,
                                                                              string collectionName,
                                                                              string environment,
                                                                              string serviceName)
            where TSettingsEndpoint : class
        {
            // recuperando configuraciones para el servicio
            var serviceSettings = mongoConnection.GetEndpoint<TSettingsEndpoint>(databaseName, collectionName, environment, serviceName);

            // evaluando configuraciones
            if (serviceSettings is null)
                // registrando log
                throw new Exception($"Invalid settings for '{serviceName}'");

            return serviceSettings;
        }

        public static async Task RegisterPayloadAsync<TPayload>(IMongoConnection mongoConnection, string databaseName,
                                                                              string collectionName,
                                                                              string environment,
                                                                              string serviceName,
                                                                              string name,
                                                       CE_RequestBase requestBase,
                                                       TPayload payload,
                                                       CancellationToken cancellationToken = default,
                                                       [CallerFilePath] string executionOnFile = "",
                                                       [CallerMemberName] string executionOnMember = "")
       where TPayload : class
        {
            // registrando payload de operación
            await mongoConnection.InsertOneAsync(
            databaseName, collectionName,
                new CE_Event<TPayload>
                {
                    Name = name,
                    Environment = environment,
                    ExecutionTrackingCode = "",//_executionTrackingCode,
                    ExecutionOnFile = executionOnFile,
                    ExecutionOnMember = executionOnMember,
                    TrackingCode = requestBase?.TrackingCode,
                    FromIP = requestBase?.Caller?.FromIP,
                    Payload = payload
                },
                null,
                true,
                cancellationToken);
        }


        #endregion
    }

    public class CE_Event<TPayload>
      where TPayload : class
    {
        // =============================
        // auto propiedades

        #region Auto Propiedades

        public string Name { set; get; }
        public string Environment { set; get; }
        public string ExecutionTrackingCode { set; get; }
        public string ExecutionOnFile { set; get; }
        public string ExecutionOnMember { set; get; }
        public string TrackingCode { set; get; }
        public string FromIP { set; get; }
        public TPayload Payload { set; get; }
        public DateTime RegisteredAt { set; get; } = DateTime.Now;

        #endregion
    }

}
