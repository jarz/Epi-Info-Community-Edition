using System;
using System.Collections.Generic;
using ComponentArt.Win.DataVisualization.Charting;

namespace EpiDashboard.Controls.Charting
{
    internal static class ComponentArtChartOptions
    {
        internal static void FromParameters(ChartParametersBase parameters, ChartRenderOptions options)
        {
            options.ColumnNames = CopyList(parameters.ColumnNames);
            options.StrataVariableNames = CopyList(parameters.StrataVariableNames);
            options.GadgetTitle = parameters.GadgetTitle;
            options.ChartWidth = parameters.ChartWidth;
            options.ChartHeight = parameters.ChartHeight;
            options.Palette = parameters.Palette;
            options.UseRefValues = parameters.UseRefValues;
            options.ShowGridLines = parameters.ShowGridLines;
            options.ShowAnnotations = parameters.ShowAnnotations;
            options.Y2ShowAnnotations = parameters.Y2ShowAnnotations;
            options.Y2LineDashStyle = ConvertEnum<ChartLineDashStyle>(parameters.Y2LineDashStyle);
            options.Y2LineThickness = parameters.Y2LineThickness;
            options.YAxisFormat = parameters.YAxisFormat;
            options.YAxisLabel = parameters.YAxisLabel;
            options.Y2AxisLabel = parameters.Y2AxisLabel;
            options.Y2AxisLegendTitle = parameters.Y2AxisLegendTitle;
            options.XAxisLabel = parameters.XAxisLabel;
            options.XAxisLabelType = parameters.XAxisLabelType;
            options.XAxisAngle = parameters.XAxisAngle;
            options.ChartTitle = parameters.ChartTitle;
            options.ChartSubTitle = parameters.ChartSubTitle;
            options.ShowLegend = parameters.ShowLegend;
            options.ShowLegendBorder = parameters.ShowLegendBorder;
            options.ShowLegendVarNames = parameters.ShowLegendVarNames;
            options.LegendFontSize = parameters.LegendFontSize;
            options.LegendDock = ConvertEnum<ChartLegendDock>(parameters.LegendDock);
            options.YAxisFontSize = parameters.YAxisFontSize;
            options.YAxisLabelFontSize = parameters.YAxisLabelFontSize;
            options.XAxisFontSize = parameters.XAxisFontSize;
            options.XAxisLabelFontSize = parameters.XAxisLabelFontSize;
        }

        internal static void ToParameters(ChartRenderOptions options, ChartParametersBase parameters)
        {
            parameters.ColumnNames = CopyList(options.ColumnNames);
            parameters.StrataVariableNames = CopyList(options.StrataVariableNames);
            parameters.GadgetTitle = options.GadgetTitle;
            parameters.ChartWidth = options.ChartWidth;
            parameters.ChartHeight = options.ChartHeight;
            parameters.Palette = options.Palette;
            parameters.UseRefValues = options.UseRefValues;
            parameters.ShowGridLines = options.ShowGridLines;
            parameters.ShowAnnotations = options.ShowAnnotations;
            parameters.Y2ShowAnnotations = options.Y2ShowAnnotations;
            parameters.Y2LineDashStyle = ConvertEnum<LineDashStyle>(options.Y2LineDashStyle);
            parameters.Y2LineThickness = options.Y2LineThickness;
            parameters.YAxisFormat = options.YAxisFormat;
            parameters.YAxisLabel = options.YAxisLabel;
            parameters.Y2AxisLabel = options.Y2AxisLabel;
            parameters.Y2AxisLegendTitle = options.Y2AxisLegendTitle;
            parameters.XAxisLabel = options.XAxisLabel;
            parameters.XAxisLabelType = options.XAxisLabelType;
            parameters.XAxisAngle = options.XAxisAngle;
            parameters.ChartTitle = options.ChartTitle;
            parameters.ChartSubTitle = options.ChartSubTitle;
            parameters.ShowLegend = options.ShowLegend;
            parameters.ShowLegendBorder = options.ShowLegendBorder;
            parameters.ShowLegendVarNames = options.ShowLegendVarNames;
            parameters.LegendFontSize = options.LegendFontSize;
            parameters.LegendDock = ConvertEnum<Dock>(options.LegendDock);
            parameters.YAxisFontSize = options.YAxisFontSize;
            parameters.YAxisLabelFontSize = options.YAxisLabelFontSize;
            parameters.XAxisFontSize = options.XAxisFontSize;
            parameters.XAxisLabelFontSize = options.XAxisLabelFontSize;
        }

        internal static List<string> CopyList(IList<string> values)
        {
            return values == null ? null : new List<string>(values);
        }

        internal static T ConvertEnum<T>(Enum value) where T : struct
        {
            string name = value.ToString();
            if (!Enum.IsDefined(typeof(T), name))
            {
                throw new ArgumentOutOfRangeException("value", name, "Unsupported chart option for " + typeof(T).Name);
            }
            return (T)Enum.Parse(typeof(T), name);
        }
    }
}
