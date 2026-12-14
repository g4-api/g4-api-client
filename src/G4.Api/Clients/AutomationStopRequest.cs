using G4.Plugins.Engine;

using Microsoft.Extensions.Logging;

using System;
using System.Diagnostics;
using System.Threading;

namespace G4.Api.Clients
{
    /// <summary>
    /// Stops every run of an automation on behalf of the clients, and waits for the runs to end.
    /// </summary>
    /// <remarks>
    /// The automation client and the flows client stop a run the same way, so the request lives here once. The
    /// engine does the stopping: it finds the runs by the automation id, ends them and closes the drivers they
    /// opened. The clients keep no list of runs and close no driver themselves.
    /// </remarks>
    internal static class AutomationStopRequest
    {
        // How often the request checks whether the stopped runs have ended.
        private const int PollIntervalMilliseconds = 50;

        // How long the request waits for the stopped runs to end before it reports a failure. A run ends
        // when the rule that is running returns, which is quick once the stop has closed its driver.
        private static readonly TimeSpan s_stopTimeout = TimeSpan.FromSeconds(60);

        /// <summary>
        /// Asks every run of the automation to stop and waits until none of them is in progress.
        /// </summary>
        /// <param name="automationId">The id of the automation, or the group id of one invocation of it.</param>
        /// <param name="logger">The logger that receives a failure of the request.</param>
        /// <returns>0 when the runs have ended, or when there was no run to stop; otherwise 1.</returns>
        public static int Invoke(string automationId, ILogger logger)
        {
            try
            {
                // Ask the engine to stop every run of the automation: all data rows, stages, jobs and lanes.
                AutomationInvoker.RequestStop(automationId);

                // Wait for the runs to end, so the caller can say "stopped" when that is true.
                var stopwatch = Stopwatch.StartNew();

                while (AutomationInvoker.TestRunning(automationId))
                {
                    // Report a failure when the runs are still ending after the time allowed.
                    if (stopwatch.Elapsed > s_stopTimeout)
                    {
                        logger?.LogWarning(
                            message: "The automation '{AutomationId}' was asked to stop and is still ending.",
                            args: automationId
                        );

                        return 1;
                    }

                    Thread.Sleep(PollIntervalMilliseconds);
                }

                return 0;
            }
            catch (Exception e)
            {
                // A stop request never throws to its caller; the exit code reports the failure.
                logger?.LogError(
                    exception: e,
                    message: "The automation '{AutomationId}' could not be stopped: {Message}",
                    automationId,
                    e.GetBaseException().Message
                );

                return 1;
            }
        }
    }
}
