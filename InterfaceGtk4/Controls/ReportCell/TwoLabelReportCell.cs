/*

*/

using Gtk;
using InterfaceGtk4;

namespace StorageAndTrade;

[GObject.Subclass<Box>("TwoLabelReportCell")]
public partial class TwoLabelReportCell : Box, IReportCell
{
    public static TwoLabelReportCell New() => NewWithOrientation(Orientation.Horizontal);

    public static TwoLabelReportCell NewWithOrientation(Orientation orientation)
    {
        TwoLabelReportCell w = NewWithProperties([]);
        w.SetOrientation(orientation);
        w.Separator.SetOrientation(orientation);
        return w;
    }

    partial void Initialize()
    {
        Append(Cell1);
        Append(Separator);
        Append(Cell2);
    }

    public Separator Separator { get; } = Separator.New(Orientation.Horizontal);
    public LabelReportCell Cell1 { get; } = LabelReportCell.New();
    public LabelReportCell Cell2 { get; } = LabelReportCell.New();

    public GObject.Object? Row { get; set; }

    public void SetValue(params ReadOnlySpan<object?> p)
    {
        Cell1.SetValue(p is { Length: > 0 } ? p[0] : null);
        Cell2.SetValue(p is { Length: > 1 } ? p[1] : null);
    }
}