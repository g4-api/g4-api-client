using G4.Api;
using G4.Models;
using G4.Plugins.Engine;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace G4.UnitTests.Engine
{
    [TestClass]
    [TestCategory("Engine")]
    [TestCategory("StopAutomation")]
    [TestCategory("UnitTest")]
    public class StopAutomationTests
    {
        // The argument of the log rule that follows the stop; it must never be reported as invoked.
        private const string AfterArgument = "after-stop";

        // The names of the data rows; each row logs its own name, which is how a test counts the rows that ran.
        private static readonly string[] s_rowNames = ["row-a", "row-b", "row-c", "row-d"];

        // How long a test waits for the engine to mark a run as stopped before it gives up.
        private static readonly TimeSpan s_stopWaitTimeout = TimeSpan.FromSeconds(30);

        /// <summary>
        /// Gets or sets the test context that supplies the licensed username used by the automations.
        /// </summary>
        public TestContext TestContext { get; set; }

        [TestMethod(DisplayName = "Verify that the StopAutomation rule of one data row stops every data row: " +
            "the rows that wait for their turn do not start, and nothing after the stop runs.")]
        [DoNotParallelize]
        public void StopAutomationRuleStopsEveryDataRowTest()
        {
            // Arrange: four data rows that run one at a time; each row logs its name, stops, and logs again.
            var stopRule = new ActionRuleModel { PluginName = "StopAutomation" };
            var id = NewId();
            var automation = NewAutomation(TestContext, id, stopRule);
            var client = new G4Client();
            var invoked = new ConcurrentQueue<string>();
            client.Automation.RuleInvoked += (_, e) => invoked.Enqueue($"{e.Rule.Argument}");

            // Act: run the automation; the first row asks the whole automation to stop.
            client.Automation.Invoke(automation);

            // Count the rows that ran by the names they logged.
            var rowsCount = invoked.Distinct().Count(i => s_rowNames.Contains(i));

            // Assert: one row ran, and no row reached the rule after the stop.
            Assert.AreEqual(expected: 1, actual: rowsCount);
            Assert.DoesNotContain(notExpected: AfterArgument, collection: invoked);
        }

        [TestMethod(DisplayName = "Verify that a Stop request of the client stops every data row of the " +
            "automation, returns after the runs have ended, and reports success.")]
        [DoNotParallelize]
        public void StopAutomationStopsEveryDataRowTest()
        {
            // Arrange: four data rows that run one at a time; each row logs its name and then logs again.
            var id = NewId();
            var pauseRule = new ActionRuleModel { Argument = "pause", PluginName = "WriteLog" };
            var automation = NewAutomation(TestContext, id, pauseRule);
            var client = new G4Client();
            var invoked = new ConcurrentQueue<string>();
            var stoppedCodes = new ConcurrentQueue<int>();
            Task<int> stopTask = default;

            // Send the Stop request from another thread while the first row runs, as a user does, and hold the
            // row until the engine has marked it as stopped, so the outcome does not depend on timing.
            client.Automation.AutomationStopped += (_, exitCode) => stoppedCodes.Enqueue(exitCode);
            client.Automation.RuleInvoked += (_, e) =>
            {
                invoked.Enqueue($"{e.Rule.Argument}");

                if (stopTask == default && s_rowNames.Contains($"{e.Rule.Argument}"))
                {
                    stopTask = Task.Run(() => client.Automation.StopAutomation(id));
                    SpinWait.SpinUntil(
                        condition: () => AutomationInvoker.TestStopRequested(id),
                        timeout: s_stopWaitTimeout
                    );
                }
            };

            // Act: run the automation and collect the answer of the Stop request.
            client.Automation.Invoke(automation);
            var exitCode = stopTask.GetAwaiter().GetResult();

            // Count the rows that ran by the names they logged.
            var rowsCount = invoked.Distinct().Count(i => s_rowNames.Contains(i));

            // Assert: the request succeeded after the runs ended, one row ran, and nothing after the stop ran.
            Assert.AreEqual(expected: 0, actual: exitCode);
            Assert.IsFalse(AutomationInvoker.TestRunning(id));
            Assert.AreEqual(expected: 1, actual: rowsCount);
            Assert.DoesNotContain(notExpected: AfterArgument, collection: invoked);
            Assert.AreEqual(expected: 0, actual: stoppedCodes.Single());
        }

        [TestMethod(DisplayName = "Verify that a Stop request for an automation that is not running succeeds " +
            "and still notifies the subscribers, for the automation client and for the flows client.")]
        public void StopAutomationUnknownAutomationTest()
        {
            // Arrange: both clients, each with a subscriber to its stopped event.
            var client = new G4Client();
            var id = NewId();
            var automationCodes = new ConcurrentQueue<int>();
            var flowCodes = new ConcurrentQueue<int>();
            client.Automation.AutomationStopped += (_, exitCode) => automationCodes.Enqueue(exitCode);
            client.Flows.AutomationStopped += (_, exitCode) => flowCodes.Enqueue(exitCode);

            // Act: ask both clients to stop an automation no run belongs to.
            var automationExitCode = client.Automation.StopAutomation(id);
            var flowExitCode = client.Flows.StopAutomation(id);

            // Assert: both requests succeeded, and each client notified its own subscribers once.
            Assert.AreEqual(expected: 0, actual: automationExitCode);
            Assert.AreEqual(expected: 0, actual: flowExitCode);
            Assert.AreEqual(expected: 0, actual: automationCodes.Single());
            Assert.AreEqual(expected: 0, actual: flowCodes.Single());
        }

        // Creates a simulator automation with the given id that runs once per data row, one row at a time. Each
        // row logs its own name, runs the given rule, and logs the after-stop argument.
        private static G4AutomationModel NewAutomation(
            TestContext testContext,
            string id,
            G4RuleModelBase rule
        )
        {
            // Write the rows as Base64 of their JSON array, the shape the clients send.
            var rowsJson = JsonSerializer.Serialize(s_rowNames.Select(name => new { Name = name }));
            var source = Convert.ToBase64String(Encoding.UTF8.GetBytes(rowsJson));

            return new G4AutomationModel
            {
                Authentication = new AuthenticationModel
                {
                    Username = $"{testContext.Properties["G4.Username"]}"
                },
                DataSource = new G4DataProviderModel { Type = "Json", Source = source },
                DriverParameters = new Dictionary<string, object>
                {
                    ["driver"] = "SimulatorDriver",
                    ["driverBinaries"] = "."
                },
                Reference = new G4AutomationReferenceModel { Id = id },
                Settings = new G4SettingsModel
                {
                    AutomationSettings = new AutomationSettingsModel { MaxParallel = 1 }
                },
                Stages =
                [
                    new G4StageModel
                    {
                        Jobs =
                        [
                            new G4JobModel
                            {
                                Rules =
                                [
                                    new ActionRuleModel { Argument = "{{$ columns.Name }}", PluginName = "WriteLog" },
                                    rule,
                                    new ActionRuleModel { Argument = AfterArgument, PluginName = "WriteLog" }
                                ]
                            }
                        ]
                    }
                ]
            };
        }

        // Creates a unique automation id, so a Stop request of one test never reaches the run of another.
        private static string NewId()
        {
            return $"stop-tests-{Guid.NewGuid():N}";
        }
    }
}
