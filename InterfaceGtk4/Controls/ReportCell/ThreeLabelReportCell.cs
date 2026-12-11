/*

*/

using Gtk;
using InterfaceGtk4;

namespace StorageAndTrade;

[GObject.Subclass<Box>("ThreeLabelReportCell")]
public partial class ThreeLabelReportCell : Box, IReportCell
{
    public static ThreeLabelReportCell New() => NewWithOrientation(Orientation.Horizontal);

    public static ThreeLabelReportCell NewWithOrientation(Orientation orientation)
    {
        ThreeLabelReportCell w = NewWithProperties([]);
        w.SetOrientation(orientation);
        return w;
    }

    partial void Initialize()
    {
        Append(Cell1);
        Append(Cell2);
        Append(Cell3);
    }

    public LabelReportCell Cell1 { get; } = LabelReportCell.New();
    public LabelReportCell Cell2 { get; } = LabelReportCell.New();
    public LabelReportCell Cell3 { get; } = LabelReportCell.New();

    public GObject.Object? Row { get; set; }

    public void SetValue(params ReadOnlySpan<object?> p)
    {
        Cell1.SetValue(p is { Length: > 0 } ? p[0] : null);
        Cell2.SetValue(p is { Length: > 1 } ? p[1] : null);
        Cell3.SetValue(p is { Length: > 2 } ? p[2] : null);
    }
}