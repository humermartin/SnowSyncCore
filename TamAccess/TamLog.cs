using System;
using System.Diagnostics;

namespace TamLogging
{
    public class TamLog
    {
        public static readonly String LOGGER = "TamAccess";
        private TraceSource _source = new TraceSource(LOGGER);
        public string ApplicationName { get; set; }

        public TamLog()
        {
            ApplicationName = "";
        }

        public TamLog(String name, String appName)
        {
            _source = new TraceSource(name);
            ApplicationName = appName;
        }

        public void LogVerbose(String message)
        {
            _source.TraceEvent(TraceEventType.Verbose, 0, message);
        }

        public void Log(String message)
        {
            _source.TraceEvent(TraceEventType.Information, 0, "" + ApplicationName + ": " + message);
        }

        public void Info(String message, Exception exc = null)
        {
            _source.TraceEvent(TraceEventType.Information, 0, "" + ApplicationName + ": " + message, exc);
        }

        public void Debug(String message, Exception exc = null)
        {
            _source.TraceEvent(TraceEventType.Verbose, 0, "" + ApplicationName + ": " + message, exc);
        }

        public void Warn(String message, Exception exc = null)
        {
            _source.TraceEvent(TraceEventType.Warning, 0, "" + ApplicationName + ": " + message, exc);
        }

        public void Error(String message, Exception exc = null)
        {
            _source.TraceEvent(TraceEventType.Error, 0, "" + ApplicationName + ": " + message, exc);
        }
    }
}
