    
namespace koin.domain.Entities.Mongo
{
    // =================================
    // clases 

    #region Clases

    public sealed class CC_EndpointApiAllEnviroments_BaseSettings
    {
        // =================================
        // auto propiedades 

        #region Auto Propiedades

        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public bool Active { get; set; }
        public DateTime Created { get; set; }

        #endregion
    }

    public sealed class CC_EndpointApiAllEnviroments<TEndpointApiBaseEnvironment>
        where TEndpointApiBaseEnvironment : class
    {
        // =================================
        // auto propiedades 

        #region Auto Propiedades

        public CC_EndpointApiAllEnviroments_BaseSettings BaseSettings { set; get; } = default!;
        public TEndpointApiBaseEnvironment? Development { set; get; }
        public TEndpointApiBaseEnvironment? Staging { set; get; }
        public TEndpointApiBaseEnvironment? Production { set; get; }

        #endregion
    }
    public class ApiAgil
    {
        public string UrlBase { set; get; } = default!;
        public byte TimeOut { set; get; }
    }

    public class ApiNMViajes
    {
        public string UrlBase { set; get; } = default!;
        public byte TimeOut { set; get; }
    }

    public class MicrositesEndPoint { 
        public string Microsite { get; set; } = default!;
        public byte TimeOut { set; get; }
        public string UrlBase { set; get; } = default!;
        public string UrlPageBase { set; get; } = default!;
    }
    public class Credentials { 
        public string Currency { get; set; } = default!;
        public string Application { get; set; } = default!;
        public string Company { get; set; } = default!;
        public string Key { get; set; } = default!;
        public string PayinAmount { get; set; } = default!;
        public string PayinMerchantID { get; set; } = default!;
        public string PayinMerchantOperationNumber { get; set; } = default!;
    }
    public class CC_EndpointApiBaseEnvironment
    {
        // =================================
        // auto propiedades

        #region Auto Propiedades
        //public ApiAgil Agil { get; set; }
        //public ApiNMViajes NMViajes { get; set; }
        //public string UrlBase { set; get; } = default!;
        //public byte TimeOut { set; get; }
        public string UrlBase { set; get; } = default!;
        public string UrlBaseStatus { set; get; } = default!;
        public List<MicrositesEndPoint> Microsites { get; set; }
        public List<Credentials> Credentials { get; set; }

        #endregion
    }

    #endregion
}
