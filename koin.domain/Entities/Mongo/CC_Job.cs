namespace koin.domain.Entities.Mongo
{
    // =================================
    // clases 

    #region Clases

    public class CC_JobAllEnvironments<TJobBaseEnvironment>
        where TJobBaseEnvironment : class
    {
        // =================================
        // auto propiedades 

        #region Auto Propiedades

        public string ClassName { set; get; } = default!;
        public TJobBaseEnvironment? Development { set; get; }
        public TJobBaseEnvironment? Staging { set; get; }
        public TJobBaseEnvironment? Production { set; get; }

        #endregion
    }

    public class CC_JobBaseEnvironment
    {
        // =================================
        // auto propiedades 

        #region Auto Propiedades

        public bool Enable { set; get; }
        public string Source { set; get; } = default!;
        public string Namespace { set; get; } = default!;
        public string CronExpression { set; get; } = default!;

        #endregion
    }

    #endregion
}
