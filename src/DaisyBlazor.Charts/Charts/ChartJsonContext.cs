using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace DaisyBlazor.Charts;

/// <summary>
/// Source-generated JSON for the layouts the charts read, and for the nested models their specs hold.
/// A chart's layout type must be listed here.
/// </summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, Converters = [typeof(FiniteDoubleConverter)])]
[JsonSerializable(typeof(HierarchyNode))]
[JsonSerializable(typeof(ShapePoint))]
[JsonSerializable(typeof(BarLayout))]
[JsonSerializable(typeof(BeeswarmLayout))]
[JsonSerializable(typeof(BoxPlotLayout))]
[JsonSerializable(typeof(BulletLayout))]
[JsonSerializable(typeof(BumpLayout))]
[JsonSerializable(typeof(CalendarHeatmapLayout))]
[JsonSerializable(typeof(CandlestickLayout))]
[JsonSerializable(typeof(ChordLayout))]
[JsonSerializable(typeof(ChoroplethLayout))]
[JsonSerializable(typeof(Column3DLayout))]
[JsonSerializable(typeof(ComboLayout))]
[JsonSerializable(typeof(ContourLayout))]
[JsonSerializable(typeof(DumbbellLayout))]
[JsonSerializable(typeof(FunnelLayout))]
[JsonSerializable(typeof(GanttLayout))]
[JsonSerializable(typeof(GaugeLayout))]
[JsonSerializable(typeof(GraphLayout))]
[JsonSerializable(typeof(HeatmapLayout))]
[JsonSerializable(typeof(HexbinLayout))]
[JsonSerializable(typeof(HierarchyLayout))]
[JsonSerializable(typeof(HistogramLayout))]
[JsonSerializable(typeof(LineLayout))]
[JsonSerializable(typeof(LinearGaugeLayout))]
[JsonSerializable(typeof(LollipopLayout))]
[JsonSerializable(typeof(MarimekkoLayout))]
[JsonSerializable(typeof(ParallelLayout))]
[JsonSerializable(typeof(ParetoLayout))]
[JsonSerializable(typeof(PieLayout))]
[JsonSerializable(typeof(PolarAreaLayout))]
[JsonSerializable(typeof(PolarLayout))]
[JsonSerializable(typeof(PriceActionLayout))]
[JsonSerializable(typeof(RadarLayout))]
[JsonSerializable(typeof(RadialBarLayout))]
[JsonSerializable(typeof(RangeAreaLayout))]
[JsonSerializable(typeof(RangeBarLayout))]
[JsonSerializable(typeof(RangeSelectorLayout))]
[JsonSerializable(typeof(RidgelineLayout))]
[JsonSerializable(typeof(SankeyLayout))]
[JsonSerializable(typeof(ScatterLayout))]
[JsonSerializable(typeof(ShapeLayout))]
[JsonSerializable(typeof(SlopeLayout))]
[JsonSerializable(typeof(SmithLayout))]
[JsonSerializable(typeof(SparkLayout))]
[JsonSerializable(typeof(StreamLayout))]
[JsonSerializable(typeof(ViolinLayout))]
[JsonSerializable(typeof(WaffleLayout))]
[JsonSerializable(typeof(WaterfallLayout))]
internal sealed partial class ChartJsonContext : JsonSerializerContext
{
    internal static JsonTypeInfo<TLayout> Layout<TLayout>() =>
        (JsonTypeInfo<TLayout>?)Default.GetTypeInfo(typeof(TLayout))
        ?? throw new NotSupportedException($"{typeof(TLayout)} is not a layout of the chart module.");
}
