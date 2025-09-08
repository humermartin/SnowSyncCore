using System;
using System.Data.Entity.Validation;
using System.Diagnostics;


namespace Logging
{
    public class Log
    {
        public static readonly String LOGGER = "LOGGER";

        public Log(String name)
        {
            _source = new TraceSource(name);
        }

        private TraceSource _source = new TraceSource(LOGGER);

        public void Info(String message, Exception exc = null)
        {
            handleLog(TraceEventType.Information, 0, message, exc);
        }

        public void Debug(String message, Exception exc = null)
        {
            handleLog(TraceEventType.Verbose, 0, message, exc);
        }

        public void Warn(String message, Exception exc = null)
        {
            handleLog(TraceEventType.Warning, 0, message, exc);
        }

        public void Error(String message, Exception exc = null)
        {
            handleLog(TraceEventType.Error, 0, message, exc);
        }

        public void Info(int id, String message, Exception exc = null)
        {
            handleLog(TraceEventType.Information, id, message, exc);
        }

        public void Debug(int id, String message, Exception exc = null)
        {
            handleLog(TraceEventType.Verbose, id, message, exc);
        }

        public void Warn(int id, String message, Exception exc = null)
        {
            handleLog(TraceEventType.Warning, id, message, exc);
        }

        public void Error(int id, String message, Exception exc = null)
        {
            handleLog(TraceEventType.Error, id, message, exc);
        }

        public void Info(Exception exc)
        {
            handleLog(TraceEventType.Information, 0, exc);
        }

        public void Debug(Exception exc)
        {
            handleLog(TraceEventType.Verbose, 0, exc);
        }

        public void Warn(Exception exc)
        {
            handleLog(TraceEventType.Warning, 0, exc);
        }

        public void Error(Exception exc)
        {
            handleLog(TraceEventType.Error, 0, exc);
        }

        private void handleLog(TraceEventType type, int id, Exception exc)
        {
            handleLog(type, id, exc != null ? " : " + exc : "null??", exc);
        }

        private void handleLog(TraceEventType type, int id, String message, Exception exc) 
        {
            if (exc != null)
            {
                if (exc is DbEntityValidationException)
                {
                    DbEntityValidationException dbValExc = exc as DbEntityValidationException;
                    foreach (var eve in dbValExc.EntityValidationErrors)
                    {
                        _source.TraceEvent(type, id, "Entity of type \"{0}\" in state \"{1}\" has the following validation errors:", eve.Entry.Entity.GetType().Name, eve.Entry.State);
                        foreach (var ve in eve.ValidationErrors)
                        {
                            _source.TraceEvent(type, id, "- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage);
                        }
                    }
                }
                _source.TraceEvent(type, id, message + " : " + exc);
            }
            else
                _source.TraceEvent(type, id, message);
        }

    }
}
