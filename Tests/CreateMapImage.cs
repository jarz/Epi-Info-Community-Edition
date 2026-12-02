using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests
{
    [TestClass]
    public class CreateMapImage
    {
        [TestMethod]
        public void Create()
        {
            var repositoryDirectory = new DirectoryInfo(Path.GetDirectoryName(typeof(CreateMapImage).Assembly.Location));
            while (repositoryDirectory != null &&
                !File.Exists(Path.Combine(repositoryDirectory.FullName, @"Epi.Core\Projects\Sample\birthsMexico.map7")))
            {
                repositoryDirectory = repositoryDirectory.Parent;
            }

            Assert.IsNotNull(repositoryDirectory, "Could not locate the Community Edition sample map.");

            var coreDirectory = Path.Combine(repositoryDirectory.FullName, "Epi.Core");
            var previousDirectory = Environment.CurrentDirectory;
            try
            {
                Environment.CurrentDirectory = coreDirectory;
                var mapPath = Path.Combine(coreDirectory, @"Projects\Sample\birthsMexico.map7");
                new EpiDashboard.Common().CreateMapImage(mapPath);
            }
            finally
            {
                Environment.CurrentDirectory = previousDirectory;
            }
        }
    }
}
