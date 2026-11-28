using System;
using System.Collections.Generic;
using System.Windows;
using ComponentArt.Win.DataVisualization.Charting;
using EpiDashboard.Gadgets.Charting;

namespace EpiDashboard.Controls.Charting
{
    public sealed class ComponentArtLineChartRenderer : ILineChartRenderer
    {
        public FrameworkElement Render(DashboardHelper dashboardHelper, LineChartRenderOptions options, List<XYColumnChartData> data)
        {
            if (options == null) throw new ArgumentNullException("options");
            if (data == null) throw new ArgumentNullException("data");
            return new LineChart(dashboardHelper, ToParameters(options), data);
        }

        public static LineChartRenderOptions FromParameters(LineChartParameters parameters)
        {
            if (parameters == null) throw new ArgumentNullException("parameters");
            LineChartRenderOptions options = new LineChartRenderOptions
            {
                LineKind = ComponentArtChartOptions.ConvertEnum<ChartLineKind>(parameters.LineKind),
                LineThickness = parameters.LineThickness,
                Y2AxisFormat = parameters.Y2AxisFormat
            };
            ComponentArtChartOptions.FromParameters(parameters, options);
            // LineChartParametersBase hides these members of ChartParametersBase.
            options.PaletteColors = ComponentArtChartOptions.CopyList(parameters.PaletteColors);
            options.Y2LineKind = ComponentArtChartOptions.ConvertEnum<ChartLineKind>(parameters.Y2LineKind);
            options.ChartStrataTitle = parameters.ChartStrataTitle;
            return options;
        }

        public static LineChartParameters ToParameters(LineChartRenderOptions options)
        {
            if (options == null) throw new ArgumentNullException("options");
            LineChartParameters parameters = new LineChartParameters
            {
                LineKind = ComponentArtChartOptions.ConvertEnum<LineKind>(options.LineKind),
                LineThickness = options.LineThickness,
                Y2AxisFormat = options.Y2AxisFormat
            };
            ComponentArtChartOptions.ToParameters(options, parameters);
            parameters.PaletteColors = ComponentArtChartOptions.CopyList(options.PaletteColors);
            parameters.Y2LineKind = ComponentArtChartOptions.ConvertEnum<LineKind>(options.Y2LineKind);
            parameters.ChartStrataTitle = options.ChartStrataTitle;
            return parameters;
        }
    }
}
