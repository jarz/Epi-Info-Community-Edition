using System;
using System.Collections.Generic;
using System.Reflection;
using EpiDashboard;
using EpiDashboard.Controls.Charting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Epi.UnitTests.Charting
{
    [TestClass]
    public class LineChartAdapterTests
    {
        [TestMethod]
        public void RendererOptions_RoundTripLineChartSettings()
        {
            LineChartParameters original = new LineChartParameters();
            foreach (PropertyInfo option in typeof(LineChartRenderOptions).GetProperties())
            {
                PropertyInfo parameter = typeof(LineChartParameters).GetProperty(option.Name);
                Assert.IsNotNull(parameter, option.Name);
                Type type = parameter.PropertyType;
                object value;
                if (type.IsEnum)
                {
                    Array values = Enum.GetValues(type);
                    value = values.GetValue(values.Length - 1);
                }
                else if (type == typeof(string)) value = option.Name + " value";
                else if (type == typeof(bool)) value = true;
                else if (type == typeof(double)) value = 42.5;
                else if (type == typeof(int)) value = 3;
                else if (type == typeof(List<string>)) value = new List<string> { option.Name, "second" };
                else throw new AssertFailedException("No test value for " + option.Name);
                parameter.SetValue(original, value, null);
            }

            LineChartRenderOptions options = ComponentArtLineChartRenderer.FromParameters(original);
            LineChartParameters restored = ComponentArtLineChartRenderer.ToParameters(options);

            foreach (PropertyInfo option in typeof(LineChartRenderOptions).GetProperties())
            {
                PropertyInfo parameter = typeof(LineChartParameters).GetProperty(option.Name);
                object expected = parameter.GetValue(original, null);
                object actual = parameter.GetValue(restored, null);
                if (expected is List<string>)
                {
                    CollectionAssert.AreEqual((List<string>)expected, (List<string>)actual, option.Name);
                    Assert.AreNotSame(expected, actual, option.Name);
                }
                else
                {
                    Assert.AreEqual(expected, actual, option.Name);
                }
            }
            Assert.AreNotSame(original.PaletteColors, options.PaletteColors);
        }

        [TestMethod]
        public void RendererOptions_UseLinePropertiesHiddenByLegacyBaseClass()
        {
            LineChartParameters original = new LineChartParameters();
            ChartParametersBase baseParameters = original;
            original.PaletteColors = new List<string> { "#FF112233" };
            baseParameters.PaletteColors = new List<string> { "#FF445566" };
            original.Y2LineKind = ComponentArt.Win.DataVisualization.Charting.LineKind.Smooth;
            baseParameters.Y2LineKind = (ComponentArt.Win.DataVisualization.Charting.LineKind)999;

            LineChartRenderOptions options = ComponentArtLineChartRenderer.FromParameters(original);
            LineChartParameters restored = ComponentArtLineChartRenderer.ToParameters(options);

            CollectionAssert.AreEqual(original.PaletteColors, restored.PaletteColors);
            Assert.AreEqual(original.Y2LineKind, restored.Y2LineKind);
            Assert.AreEqual(ChartLineKind.Smooth, options.Y2LineKind);
        }

        [TestMethod]
        public void RendererOptions_PreserveSupportedLineKinds()
        {
            foreach (ComponentArt.Win.DataVisualization.Charting.LineKind kind
                in Enum.GetValues(typeof(ComponentArt.Win.DataVisualization.Charting.LineKind)))
            {
                LineChartParameters original = new LineChartParameters { LineKind = kind, Y2LineKind = kind };
                LineChartRenderOptions options = ComponentArtLineChartRenderer.FromParameters(original);
                LineChartParameters restored = ComponentArtLineChartRenderer.ToParameters(options);
                Assert.AreEqual(kind, restored.LineKind);
                Assert.AreEqual(kind, restored.Y2LineKind);
            }
        }

        [TestMethod]
        public void RendererOptions_RejectUnsupportedLineKind()
        {
            LineChartRenderOptions options = ComponentArtLineChartRenderer.FromParameters(new LineChartParameters());
            options.LineKind = (ChartLineKind)999;
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => ComponentArtLineChartRenderer.ToParameters(options));
        }
    }
}
