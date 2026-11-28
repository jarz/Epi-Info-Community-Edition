using System;
using System.Collections.Generic;
using System.Reflection;
using EpiDashboard;
using EpiDashboard.Controls.Charting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Epi.UnitTests.Charting
{
    [TestClass]
    public class ColumnChartAdapterTests
    {
        [TestMethod]
        public void RendererOptions_RoundTripColumnChartSettings()
        {
            ColumnChartParameters original = new ColumnChartParameters();
            foreach (PropertyInfo option in typeof(ColumnChartRenderOptions).GetProperties())
            {
                PropertyInfo parameter = typeof(ColumnChartParameters).GetProperty(option.Name);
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

            ColumnChartRenderOptions options = ComponentArtColumnChartRenderer.FromParameters(original);
            ColumnChartParameters roundTrip = ComponentArtColumnChartRenderer.ToParameters(options);

            foreach (PropertyInfo option in typeof(ColumnChartRenderOptions).GetProperties())
            {
                PropertyInfo parameter = typeof(ColumnChartParameters).GetProperty(option.Name);
                object expected = parameter.GetValue(original, null);
                object actual = parameter.GetValue(roundTrip, null);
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
        public void RendererOptions_PreserveEverySupportedVendorEnumName()
        {
            string[] names = { "Composition", "BarKind", "Y2LineKind", "Y2LineDashStyle", "LegendDock" };
            foreach (string name in names)
            {
                PropertyInfo parameter = typeof(ColumnChartParameters).GetProperty(name);
                foreach (object value in Enum.GetValues(parameter.PropertyType))
                {
                    ColumnChartParameters original = new ColumnChartParameters();
                    parameter.SetValue(original, value, null);
                    ColumnChartRenderOptions options = ComponentArtColumnChartRenderer.FromParameters(original);
                    ColumnChartParameters restored = ComponentArtColumnChartRenderer.ToParameters(options);
                    Assert.AreEqual(value, parameter.GetValue(restored, null), name + " " + value);
                }
            }
        }

        [TestMethod]
        public void RendererOptions_RejectUnsupportedValues()
        {
            ColumnChartRenderOptions options = ComponentArtColumnChartRenderer.FromParameters(new ColumnChartParameters());
            options.Composition = (ColumnComposition)999;
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => ComponentArtColumnChartRenderer.ToParameters(options));
        }

        [TestMethod]
        public void RendererOptions_DefaultsRoundTripWithIndependentCollections()
        {
            ColumnChartParameters original = new ColumnChartParameters();
            original.ColumnNames.Add("Age");
            original.StrataVariableNames.Add("Site");
            original.PaletteColors.Add("#FF112233");

            ColumnChartRenderOptions options = ComponentArtColumnChartRenderer.FromParameters(original);
            ColumnChartParameters restored = ComponentArtColumnChartRenderer.ToParameters(options);

            Assert.AreEqual(original.Composition, restored.Composition);
            Assert.AreEqual(original.BarKind, restored.BarKind);
            Assert.AreEqual(original.Y2LineKind, restored.Y2LineKind);
            Assert.AreEqual(original.Y2LineDashStyle, restored.Y2LineDashStyle);
            Assert.AreEqual(original.LegendDock, restored.LegendDock);
            Assert.AreEqual(original.ChartWidth, restored.ChartWidth);
            Assert.AreEqual(original.ChartHeight, restored.ChartHeight);
            CollectionAssert.AreEqual(original.ColumnNames, restored.ColumnNames);
            CollectionAssert.AreEqual(original.StrataVariableNames, restored.StrataVariableNames);
            CollectionAssert.AreEqual(original.PaletteColors, restored.PaletteColors);

            options.ColumnNames[0] = "Changed";
            Assert.AreEqual("Age", original.ColumnNames[0]);
            Assert.AreEqual("Age", restored.ColumnNames[0]);
        }
    }
}
