using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnicontaIntegration;

namespace AluLock.FreightCode
{
    public static class InfoLogProxy
    {
        private static readonly Lazy<ServiceReflectionWrapper> _wrapper =
            new Lazy<ServiceReflectionWrapper>(() => ServiceHost.Get("Info"));

        private static ServiceReflectionWrapper Wrapper => _wrapper.Value;

        public static void Hint(object message) => Wrapper.Call("Hint", message);
        public static void Info(object message) => Wrapper.Call("Info", message);
        public static void Warning(object message) => Wrapper.Call("Warning", message);
        public static void Error(object message) => Wrapper.Call("Error", message);

        public static void Exception(object message)
        {
            Error(message);
            throw new Exception(message.ToString());
        }

    }
}
