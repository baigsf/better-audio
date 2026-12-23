using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace BetterAudio
{
    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            AppDomain.CurrentDomain.AssemblyResolve += OnResolveEmbeddedAssembly;
            RunApp();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void RunApp()
        {
            var app = new App();
            app.InitializeComponent();
            app.Run();
        }

        private static Assembly OnResolveEmbeddedAssembly(object sender, ResolveEventArgs args)
        {
            var shortName = new AssemblyName(args.Name).Name;
            var resourceName = $"BetterAudio.Embedded.{shortName}.dll";
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                {
                    return null;
                }

                using (var ms = new MemoryStream())
                {
                    stream.CopyTo(ms);
                    return Assembly.Load(ms.ToArray());
                }
            }
        }
    }
}
