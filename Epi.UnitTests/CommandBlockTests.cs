using System;
using System.Globalization;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows.Forms;
using Epi.Windows.Analysis.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Epi.UnitTests
{
    [TestClass]
    public class CommandBlockTests
    {
        [TestMethod]
        public void ConstructorBuildsLocalizedCommandTree()
        {
            Exception failure = null;
            Thread thread = new Thread(() =>
            {
                try
                {
                    Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
                    using (CommandBlock block = new CommandBlock())
                    {
                        TreeView tree = (TreeView)block.Controls.Find("tvCommands", true)[0];
                        Assert.AreEqual("Analysis Commands", tree.Nodes[0].Text);
                        Assert.AreEqual("Data", tree.Nodes[0].Nodes[0].Text);
                        Assert.AreEqual("Read", tree.Nodes[0].Nodes[0].Nodes[0].Text);
                    }
                }
                catch (Exception ex)
                {
                    failure = ex;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            if (failure != null)
            {
                ExceptionDispatchInfo.Capture(failure).Throw();
            }
        }
    }
}
