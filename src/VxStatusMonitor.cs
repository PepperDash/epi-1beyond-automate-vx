using PepperDash.Core;
using PepperDash.Essentials.Core;

namespace PepperDash.Essentials.Plugins
{
    /// <summary>
    /// Online status of the Automate VX server. The server is a REST client, not a socket, so there is no connection to watch:
    /// the device reports every HTTP answer it gets back (<see cref="ResponseReceived"/>) and the monitor goes to warning, then error,
    /// when none arrives in time. The device sends a small request on a timer so a quiet VX still answers.
    /// </summary>
    public class VxStatusMonitor : StatusMonitorBase
    {
        public VxStatusMonitor(IKeyed parent, long warningTime, long errorTime)
            : base(parent, warningTime, errorTime)
        {
        }

        public override void Start()
        {
            StartErrorTimers();
        }

        public override void Stop()
        {
            StopErrorTimers();
        }

        /// <summary>
        /// The VX answered: it is online, and the warning and error timers start over.
        /// </summary>
        public void ResponseReceived()
        {
            Status = MonitorStatus.IsOk;
            Message = "Online";
            ResetErrorTimers();
        }
    }
}
