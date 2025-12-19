using AutoMapper;
using expertia.lib.data.nosql.mongodb.Interfaces;
using Microsoft.Extensions.Logging;

using expertia.lib.data.sql.oracle.dapper;

namespace koin.application
{
    // =============================
    // clases

    #region Clases

    public abstract class BaseFeature
    {
        // =============================
        // variables

        #region Variables

        protected readonly ILogger _logger;

        protected readonly IMapper _mapper;

        protected readonly Env1ronment _env1ronment;

        protected readonly string _executionTrackingCode = default!;

        #endregion

        // =============================
        // constructores y destructores

        #region Constructores y Destructores

        protected BaseFeature(ILogger logger,
                              IMapper mapper,
                              Env1ronment env1ronment,
                              string executionTrackingCode)
        {
            _logger = logger;
            _mapper = mapper;
            _env1ronment = env1ronment;
            _executionTrackingCode = executionTrackingCode;
        }

        #endregion
    }

    public abstract class BaseFeature1<IRepository> : BaseFeature
    {
        // =============================
        // variables

        #region Variables

        protected readonly IMongoConnection _mongoConnection;

        protected readonly IRepository _repository;

        #endregion

        // =============================
        // constructores y destructores

        #region Constructores y Destructores

        protected BaseFeature1(ILogger logger,
                               IMongoConnection mongoConnection,
                               IRepository repository,
                               IMapper mapper,
                               Env1ronment env1ronment,
                               string executionTrackingCode)
            : base(logger, mapper, env1ronment, executionTrackingCode)
        {
            _mongoConnection = mongoConnection;
            _repository = repository;
        }

        #endregion
    }

    public abstract class BaseFeature2 : BaseFeature
    {
        // =============================
        // variables

        #region Variables

        protected readonly DapperOracleConnection _dapperOracleConnection;

        #endregion

        // =============================
        // constructores y destructores

        #region Constructores y Destructores

        protected BaseFeature2(ILogger logger,
                               IMapper mapper,
                               DapperOracleConnection dapperOracleConnection,
                               Env1ronment env1ronment,
                               string executionTrackingCode)
            : base(logger, mapper, env1ronment, executionTrackingCode)
        {
            _dapperOracleConnection = dapperOracleConnection;
        }

        #endregion
    }

    #endregion
}
