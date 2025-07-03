using log4net;
using System;

namespace Project.Loggers
{
    public static class Logger
    {
        public static ILog GetLogger(Type type)
        {
            return LogManager.GetLogger(type);
        }
    }
}
