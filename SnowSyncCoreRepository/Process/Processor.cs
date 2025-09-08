using log4net;
using SnowSyncCoreRepository.Models;
using System.Collections.Generic;
using System.Configuration;
using System.Reflection;

namespace SnowSyncCoreRepository.Process
{
    public abstract class Processor
    {
        protected static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType);

        public Context Context { get; set; } = new Context();

        public abstract void Process();

        public AppSettingsModel AppSettingModel = new AppSettingsModel().GetAppSettingsModel();
    }

    public class Context
    {
        public Configuration Config { get; set; }

        public Dictionary<string, object> Properties = new Dictionary<string, object>();
    }
}
