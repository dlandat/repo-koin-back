using expertia.lib.data.nosql.mongodb.domain.Models;

namespace koin.persistence.Mongo
{
    public abstract class MongoBaseRepository
    {
        // =============================
        // variables

        #region Variables

        protected readonly CE_MongoDbCoreSettings _mongoSettings;

        #endregion

        // =============================
        // constructores y destructores

        #region Constructores y Destructores

        protected MongoBaseRepository(string database,
                                      string collection)
        {
            _mongoSettings = new CE_MongoDbCoreSettings
            {
                Database = database,
                Collection = collection
            };
        }

        #endregion
    }
}
