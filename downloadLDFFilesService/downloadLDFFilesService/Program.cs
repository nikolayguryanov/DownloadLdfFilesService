using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Topshelf;

namespace downloadLDFFilesService
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var exitCode = HostFactory.Run(x =>
            {
                x.Service<Heartbeat>(s =>
                {
                    s.ConstructUsing(heartbeat => new Heartbeat());
                    s.WhenStarted(Heartbeat => Heartbeat.Start());
                    s.WhenStopped(Heartbeat => Heartbeat.Stop());
                });

                x.RunAsLocalSystem();

                x.SetServiceName("downloadLDFFilesService");
                x.SetDisplayName("Download LDF Files Service");
                x.SetDescription("Windows service that download LDF files");
            });

            int exitCodeValue = (int)Convert.ChangeType(exitCode, exitCode.GetTypeCode());
            Environment.ExitCode = exitCodeValue;
        }
    }
}
