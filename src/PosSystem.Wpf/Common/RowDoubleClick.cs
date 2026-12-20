using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace PosSystem.Wpf.Common;

// Attached behaviour: runs a command when a DataGrid row is double-clicked,
// passing the row's item as the parameter. Keeps the view free of code-behind.
//
// Usage: <DataGrid common:RowDoubleClick.Command="{Binding EditProductCommand}" ... />
public static class RowDoubleClick
{
    public static readonly DependencyProperty CommandProperty =
        DependencyProperty.RegisterAttached("Command", typeof(ICommand), typeof(RowDoubleClick),
            new PropertyMetadata(null, OnCommandChanged));

    public static ICommand? GetCommand(DependencyObject obj) => (ICommand?)obj.GetValue(CommandProperty);

    public static void SetCommand(DependencyObject obj, ICommand? value) => obj.SetValue(CommandProperty, value);

    private static void OnCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not DataGrid grid) return;

        grid.MouseDoubleClick -= OnMouseDoubleClick;
        if (e.NewValue != null)
            grid.MouseDoubleClick += OnMouseDoubleClick;
    }

    private static void OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        var grid = (DataGrid)sender;

        // Only react to clicks on a row, not on the header, scroll bar or empty space
        var row = FindParent<DataGridRow>(e.OriginalSource as DependencyObject);
        if (row == null) return;

        var command = GetCommand(grid);
        if (command != null && command.CanExecute(row.Item))
        {
            command.Execute(row.Item);
            e.Handled = true;
        }
    }

    private static T? FindParent<T>(DependencyObject? child) where T : DependencyObject
    {
        while (child != null && child is not T)
        {
            // Text inside a cell (a Run) isn't part of the visual tree, so use its logical parent
            child = child is Visual
                ? VisualTreeHelper.GetParent(child)
                : LogicalTreeHelper.GetParent(child);
        }
        return child as T;
    }
}
