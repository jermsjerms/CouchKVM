// No-op stand-in: there is no PowerToys runner in this build.
using System;

namespace ManagedCommon
{
    public static class RunnerHelper
    {
        public static void WaitForPowerToysRunnerExitFallback(Action onExit)
        {
        }
    }
}
