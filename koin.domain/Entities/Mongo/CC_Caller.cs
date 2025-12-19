namespace koin.domain.Entities.Mongo
{
    // =================================
    // clases 

    #region Clases

    public sealed class CC_Caller
    {
        // =================================
        // auto propiedades 

        #region Auto Propiedades

        public string Company { get; set; } = default!;
        public string Application { get; set; } = default!;

        #endregion
    }

    public sealed class CC_CallerAllEnviroments<TCallerEnvironment>
        where TCallerEnvironment : class
    {
        // =================================
        // auto propiedades 

        #region Auto Propiedades

        public string Name { get; set; } = default!;
        public CC_Caller Caller { get; set; } = default!;
        public TCallerEnvironment? Development { set; get; }
        public TCallerEnvironment? Staging { set; get; }
        public TCallerEnvironment? Production { set; get; }

        #endregion
    }

    public sealed class CC_CallerEnviroment
    {
        // =================================
        // auto propiedades

        #region Auto Propiedades

        public int WebId { get; set; }
        public int Device { get; set; }

        #endregion
    }

    #endregion
}
