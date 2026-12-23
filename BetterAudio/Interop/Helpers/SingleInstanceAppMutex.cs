using System.Diagnostics;
using System.Reflection;
using System.Threading;

namespace BetterAudio.Interop.Helpers
{
    class SingleInstanceAppMutex 
    {
        private static Mutex s_mutex;

        public static bool TakeExclusivity()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var mutexName = $"Local\\{assembly.GetName().Name}-b7e4c19a-5d28-4f63-9a1e-8c3f20d6b471";

            s_mutex = new Mutex(true, mutexName, out bool mutexCreated);
            if (!mutexCreated)
            {
                Trace.WriteLine("SingleInstanceAppMutex TakeExclusivity: false");
                s_mutex = null;
                return false;
            }
            return true;
        }

        public static void ReleaseExclusivity()
        {
            s_mutex?.ReleaseMutex();
            s_mutex?.Close();
            s_mutex = null;
        }
    }
}
