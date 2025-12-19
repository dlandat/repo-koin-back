namespace koin.domain.Helpers   
{
    public static class Env1ronmentHelper
    {
        // =============================
        // propiedades estaticas

        #region Propiedades Estaticas

        public static string ASPNETCORE_ENVIRONMENT 
            => Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? string.Empty;

        public static string DOTNET_ENVIRONMENT 
            => Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? string.Empty;

        public static string API_NAME 
            => AppDomain.CurrentDomain.FriendlyName.Replace(".", "_").ToLower();

        #endregion
    }
}
