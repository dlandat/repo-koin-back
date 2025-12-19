namespace koin.domain.Entities.Mongo
{
    public sealed class CC_SettingsAllEnviroments<TSettingsEnvironment>
        where TSettingsEnvironment : class
    {
        // =================================
        // auto propiedades 

        #region Auto Propiedades

        public string Name { get; set; } = default!;
        public TSettingsEnvironment? Development { set; get; }
        public TSettingsEnvironment? Staging { set; get; }
        public TSettingsEnvironment? Production { set; get; }

        #endregion
    }
}
