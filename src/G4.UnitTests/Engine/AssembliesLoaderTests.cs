using G4.Api;
using G4.Cache;
using G4.Models;
using G4.Settings;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace G4.UnitTests.Engine
{
    [TestClass]
    [TestCategory("AssembliesLoader")]
    [TestCategory("UnitTest")]
    public class AssembliesLoaderTests
    {
        [TestMethod]
        [Ignore(IgnoreMessage = "For local testing only")]
        public void T()
        {
            var automation = JsonSerializer.Deserialize<G4AutomationModel>(File.ReadAllText(@"e:\garbage\zzzz.txt"), AppSettings.JsonOptions);
            var client = new G4Client();

            // Invoke the automation process and get the response.
            var response =client.Automation.Invoke(automation);

            // Retrieve the session information from the response.
            var session = response.Values.Last().Sessions.Last();

            var a = "";
        }

        [TestMethod(DisplayName = "Verify that the number of imported assemblies and types " +
            "meets certain criteria.")]
        public void AssembliesNumberTest()
        {
            // Instantiate an AssembliesLoader
            var loader = new AssembliesLoader();

            // Import assemblies and their types
            var actual = loader.ImportAssemblies();

            // Assert that the count of imported assemblies is not zero
            Assert.IsNotEmpty(actual);

            // Assert that the count of unique assemblies is greater than 5
            Assert.IsGreaterThan(5, actual.Select(i => i.Value.Assembly).Count());

            // Assert that the total count of types across all assemblies is greater than 50
            Assert.IsGreaterThan(50, actual.Sum(i => i.Value.Types.Count()));
        }

        [TestMethod(DisplayName = "Verify that the SetupCompleted event is raised with the " +
            "correct event arguments after importing assemblies.")]
        public void SetupCompletedEventTest()
        {
            // Instantiate an AssembliesLoader
            var loader = new AssembliesLoader();

            // Initialize the event arguments variable
            var actual = new AssembliesLoaderSetupEventArgs();

            // Subscribe to the SetupCompleted event and capture the event arguments
            loader.SetupCompleted += (s, e) => actual = e;

            // Import assemblies
            loader.ImportAssemblies();

            // Assert that the event arguments contain information about loaded files, directories, and the base directory
            Assert.IsTrue(actual.Files.Any());
            Assert.IsFalse(actual.Directories.Any());
            Assert.IsFalse(string.IsNullOrEmpty(actual.Directory));
        }
    }
}
