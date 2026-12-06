using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Data;
using System.Windows.Input;
using Assignment4Modified.Common;
using Assignment4Modified.Models;
using Assignment4Modified.Services;

namespace Assignment4Modified.ViewModels;

public class HistoryViewModel : ObservableObject
{
    private readonly DataStore store;

    private DateTime? fromDate;
    private DateTime? toDate;
    private Sale? selectedSale;

    public HistoryViewModel(DataStore store)
    {
        this.store = store;

        // Newest first
        var view = new ListCollectionView(store.Sales) { Filter = IsInRange };
        view.SortDescriptions.Add(new SortDescription(nameof(Sale.Date), ListSortDirection.Descending));
        view.SortDescriptions.Add(new SortDescription(nameof(Sale.Id), ListSortDirection.Descending));
        Sales = view;

        // A checkout on the Sales tab updates this tab straight away
        store.Sales.CollectionChanged += (_, _) => RaiseSummaryChanged();

        ClearFilterCommand = new RelayCommand(() =>
        {
            fromDate = null;
            toDate = null;
            OnPropertyChanged(nameof(FromDate));
            OnPropertyChanged(nameof(ToDate));
            ApplyFilter();
        });
    }

    public ICollectionView Sales { get; }

    // Optional date filters, inclusive on both ends
    public DateTime? FromDate
    {
        get => fromDate;
        set { if (SetProperty(ref fromDate, value)) ApplyFilter(); }
    }

    public DateTime? ToDate
    {
        get => toDate;
        set { if (SetProperty(ref toDate, value)) ApplyFilter(); }
    }

    // The sale shown in the details panel
    public Sale? SelectedSale
    {
        get => selectedSale;
        set => SetProperty(ref selectedSale, value);
    }

    // Summary of the sales currently visible (respects the date filter)
    public int SaleCount => VisibleSales.Count();
    public int ItemsSold => VisibleSales.Sum(s => s.ItemCount);
    public decimal Revenue => VisibleSales.Sum(s => s.Total);

    public bool HasNoSales => store.Sales.Count == 0;

    // "Show all" button
    public ICommand ClearFilterCommand { get; }

    private IEnumerable<Sale> VisibleSales => Sales.Cast<Sale>();

    private bool IsInRange(object obj)
    {
        if (obj is not Sale sale) return false;
        if (FromDate.HasValue && sale.Date.Date < FromDate.Value.Date) return false;
        if (ToDate.HasValue && sale.Date.Date > ToDate.Value.Date) return false;
        return true;
    }

    private void ApplyFilter()
    {
        Sales.Refresh();

        if (SelectedSale != null && !IsInRange(SelectedSale))
            SelectedSale = null;

        RaiseSummaryChanged();
    }

    private void RaiseSummaryChanged()
    {
        OnPropertyChanged(nameof(SaleCount));
        OnPropertyChanged(nameof(ItemsSold));
        OnPropertyChanged(nameof(Revenue));
        OnPropertyChanged(nameof(HasNoSales));
    }
}
