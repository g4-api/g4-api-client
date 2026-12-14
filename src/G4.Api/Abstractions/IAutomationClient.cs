using G4.Api.Models;
using G4.Models;
using G4.Models.Events;
using G4.Plugins;

using Microsoft.Extensions.Logging;

using System;
using System.Collections.Generic;

namespace G4.Api.Abstractions
{
    /// <summary>
    /// Defines a contract for automation clients that manage and monitor automation processes within the G4 system.
    /// </summary>
    public interface IAutomationClient
    {
        #region *** Events     ***
        /// <summary>
        /// Occurs when an automation synchronization callback is triggered.
        /// </summary>
        event EventHandler<AutomationCallbackEventArgs> AutomationCallback;

        /// <summary>
        /// Occurs after an automation has been invoked.
        /// </summary>
        event EventHandler<AutomationEventArgs> AutomationInvoked;

        /// <summary>
        /// Occurs before invoking an automation.
        /// </summary>
        event EventHandler<AutomationEventArgs> AutomationInvoking;

        /// <summary>
        /// Occurs when an automation request is initialized.
        /// </summary>
        event EventHandler<AutomationQueueModel> AutomationRequestInitialized;

        /// <summary>
        /// Occurs whenever the status of an automation changes.
        /// </summary>
        event EventHandler<AutomationEventArgs> AutomationStatusChanged;

        /// <summary>
        /// Occurs when the automation process has stopped, providing the exit code of the operation.
        /// </summary>
        event EventHandler<int> AutomationStopped;

        /// <summary>
        /// Occurs after a job has been invoked.
        /// </summary>
        event EventHandler<JobEventArgs> JobInvoked;

        /// <summary>
        /// Occurs before invoking a job.
        /// </summary>
        event EventHandler<JobEventArgs> JobInvoking;

        /// <summary>
        /// Occurs whenever the status of a job within an automation changes.
        /// </summary>
        event EventHandler<JobEventArgs> JobStatusChanged;

        /// <summary>
        /// Occurs after a log entry has been created.
        /// </summary>
        event EventHandler<LogEventArgs> LogCreated;

        /// <summary>
        /// Occurs before a log entry is created.
        /// </summary>
        event EventHandler<LogEventArgs> LogCreating;

        /// <summary>
        /// Occurs when an error occurs during action execution.
        /// </summary>
        event EventHandler<(RuleEventArgs EventArguments, Exception Exception)> OnRuleError;

        /// <summary>
        /// Occurs after every lane of a Parallel container has finished or was stopped.
        /// </summary>
        /// <remarks>
        /// The arguments carry the outcome of the container: error when at least one lane ended with an error.
        /// The container has no entry of its own in the status or in the response, so this event and
        /// <see cref="ParallelInvoking"/> are the only notifications that carry it.
        /// </remarks>
        event EventHandler<ParallelEventArgs> ParallelInvoked;

        /// <summary>
        /// Occurs before the lanes of a Parallel container start.
        /// </summary>
        event EventHandler<ParallelEventArgs> ParallelInvoking;

        /// <summary>
        /// Occurs after a new plugin is created.
        /// </summary>
        event EventHandler<(PluginBase Plugin, G4RuleModelBase Rule)> PluginCreated;

        /// <summary>
        /// Occurs when a rule synchronization callback is triggered.
        /// </summary>
        event EventHandler<RuleCallbackEventArgs> RuleCallback;

        /// <summary>
        /// Occurs after an action has been invoked.
        /// </summary>
        event EventHandler<RuleEventArgs> RuleInvoked;

        /// <summary>
        /// Occurs before invoking an action.
        /// </summary>
        event EventHandler<RuleEventArgs> RuleInvoking;

        /// <summary>
        /// Occurs whenever the status of a rule within an automation changes.
        /// </summary>
        event EventHandler<RuleEventArgs> RuleStatusChanged;

        /// <summary>
        /// Occurs after a stage has been invoked.
        /// </summary>
        event EventHandler<StageEventArgs> StageInvoked;

        /// <summary>
        /// Occurs before invoking a stage.
        /// </summary>
        event EventHandler<StageEventArgs> StageInvoking;

        /// <summary>
        /// Occurs whenever the status of a stage within an automation changes.
        /// </summary>
        event EventHandler<StageEventArgs> StageStatusChanged;
        #endregion

        #region *** Properties ***
        /// <summary>
        /// Gets the logger instance used for logging within the automation client.
        /// </summary>
        ILogger Logger { get; }
        #endregion

        #region *** Methods    ***
        /// <summary>
        /// Invokes automation tasks based on the provided <see cref="G4AutomationModel"/> and returns a dictionary of automation responses.
        /// </summary>
        /// <param name="automation">The automation model containing configuration and parameters for generating new automations.</param>
        /// <returns>A dictionary mapping group IDs to their corresponding <see cref="G4AutomationResponseModel"/> responses.</returns>
        IDictionary<string, G4AutomationResponseModel> Invoke(G4AutomationModel automation);

        /// <summary>
        /// Invokes automation tasks based on the provided array of queue models using default parallelism settings.
        /// </summary>
        /// <param name="queueModels">An array of <see cref="G4QueueModel"/> instances representing automation tasks.</param>
        /// <returns>A dictionary mapping group IDs to their corresponding <see cref="G4AutomationResponseModel"/> responses.</returns>
        IDictionary<string, G4AutomationResponseModel> Invoke(params G4QueueModel[] queueModels);

        /// <summary>
        /// Invokes automation tasks based on the provided array of queue models with a specified maximum degree of parallelism.
        /// </summary>
        /// <param name="maxParallel">The maximum number of tasks to run concurrently.</param>
        /// <param name="queueModels">An array of <see cref="G4QueueModel"/> instances representing automation tasks.</param>
        /// <returns>A dictionary mapping group IDs to their corresponding <see cref="G4AutomationResponseModel"/> responses.</returns>
        IDictionary<string, G4AutomationResponseModel> Invoke(int maxParallel, params G4QueueModel[] queueModels);

        /// <summary>
        /// Stops the automation process identified by the specified automation ID.
        /// </summary>
        /// <param name="automationId">The unique identifier of the automation process to stop. Cannot be null or empty.</param>
        /// <returns>An integer indicating the result of the operation. A value of 0 indicates success; any other value indicates an error.</returns>
        /// <remarks>
        /// Stops every run of the automation: all its data rows, stages, jobs and Parallel lanes, and a data row
        /// that has not started does not start. Each run closes the driver sessions it opened itself; a driver it
        /// reached with <c>Id(...)</c> stays open. The call returns when the runs have ended, or with 1 when they
        /// are still ending after 60 seconds. A rule of the automation stops it the same way with the
        /// <c>StopAutomation</c> action.
        /// </remarks>
        public int StopAutomation(string automationId);
        #endregion
    }
}
