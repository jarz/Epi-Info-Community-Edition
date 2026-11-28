using System;
using System.Collections.Generic;
using ComponentArt.Win.DataVisualization.Charting;
using EpiDashboard.Gadgets.Charting;

namespace EpiDashboard.Controls.Charting
{
    public sealed class ComponentArtColumnChartRenderer : IColumnChartRenderer
    {
        public System.Windows.FrameworkElement Render(DashboardHelper dashboardHelper, ColumnChartRenderOptions options, List<XYColumnChartData> data)
        {
            if (options == null) throw new ArgumentNullException("options");
            if (data == null) throw new ArgumentNullException("data");
            return new ColumnChart(dashboardHelper, ToParameters(options), data);
        }

        public static ColumnChartRenderOptions FromParameters(ColumnChartParameters parameters)
        {
            if (parameters == null) throw new ArgumentNullException("parameters");
            ColumnChartRenderOptions options = new ColumnChartRenderOptions
            {
                UseDiffColors = parameters.UseDiffColors,
                Composition = ComponentArtChartOptions.ConvertEnum<ColumnComposition>(parameters.Composition),
                BarSpace = parameters.BarSpace,
                Orientation = parameters.Orientation,
                BarKind = ComponentArtChartOptions.ConvertEnum<ColumnBarKind>(parameters.BarKind),
                Y2AxisType = parameters.Y2AxisType,
                YAxisFrom = parameters.YAxisFrom,
                YAxisTo = parameters.YAxisTo,
                YAxisStep = parameters.YAxisStep,
                YAxisStacked100Label = parameters.YAxisStacked100Label
            };
            ComponentArtChartOptions.FromParameters(parameters, options);
            // ColumnChartParameters hides the base property.
            options.ChartStrataTitle = parameters.ChartStrataTitle;
            options.PaletteColors = ComponentArtChartOptions.CopyList(parameters.PaletteColors);
            options.Y2LineKind = ComponentArtChartOptions.ConvertEnum<ChartLineKind>(parameters.Y2LineKind);
            return options;
        }

        public static ColumnChartParameters ToParameters(ColumnChartRenderOptions options)
        {
            if (options == null) throw new ArgumentNullException("options");
            ColumnChartParameters parameters = new ColumnChartParameters
            {
                UseDiffColors = options.UseDiffColors,
                Composition = ComponentArtChartOptions.ConvertEnum<CompositionKind>(options.Composition),
                BarSpace = options.BarSpace,
                Orientation = options.Orientation,
                BarKind = ComponentArtChartOptions.ConvertEnum<BarKind>(options.BarKind),
                Y2AxisType = options.Y2AxisType,
                YAxisFrom = options.YAxisFrom,
                YAxisTo = options.YAxisTo,
                YAxisStep = options.YAxisStep,
                YAxisStacked100Label = options.YAxisStacked100Label
            };
            ComponentArtChartOptions.ToParameters(options, parameters);
            parameters.ChartStrataTitle = options.ChartStrataTitle;
            parameters.PaletteColors = ComponentArtChartOptions.CopyList(options.PaletteColors);
            parameters.Y2LineKind = ComponentArtChartOptions.ConvertEnum<LineKind>(options.Y2LineKind);
            return parameters;
        }
    }
}
