using log4net;
using Microsoft.Extensions.Configuration;
using System.Reflection;
namespace SnowSyncCoreRepository.Tam
{
    public class TamCtx : TamAccess.Base.Tam
    {
        /// <summary>
        /// Member which holds the log4net logger
        /// </summary>
        protected static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType);

        public string ConnectionName { get; set; } = "TAMAccessEntities";

        private string _connStr;

        public string ConnStr
        {
            get
            {
                if (_connStr == null)
                {
                    IConfiguration config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
                    _connStr = config.GetConnectionString(ConnectionName);
                }
                return _connStr;
            }
            set
            {
                _connStr = value;
            }
            
        }

        public TamCtx(string connectionName = "TAMAccessEntities")
        {
            ConnectionName = connectionName;
            Initialize(ConnStr);
        }

    }
}
