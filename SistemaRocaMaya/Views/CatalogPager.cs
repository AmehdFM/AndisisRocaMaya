using System.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Assets;

namespace SistemaRocaMaya.Views;

/// <summary>Pagina en presentación una consulta ya cargada, en el orden recibido.</summary>
public sealed class CatalogPager : ObservableObject
{
    private IList _source = Array.Empty<object>();
    private int _page;
    private int _pageSize;
    private object[] _items = [];
    private string _emptyMessage = "";

    public CatalogPager(int? fixedPageSize = null)
    {
        if (fixedPageSize is <= 0) throw new ArgumentOutOfRangeException(nameof(fixedPageSize));
        _pageSize = fixedPageSize ?? RocaMayaTokens.DataGrid.PageSizeDefault;
        PageSizes = fixedPageSize is int size ? [size] : RocaMayaTokens.DataGrid.PageSizes;
        First = new RelayCommand(() => ShowPage(0), () => _page > 0);
        Previous = new RelayCommand(() => ShowPage(_page - 1), () => _page > 0);
        Next = new RelayCommand(() => ShowPage(_page + 1), () => _page < LastPage);
        Last = new RelayCommand(() => ShowPage(LastPage), () => _page < LastPage);
    }

    public IReadOnlyList<int> PageSizes { get; }

    public bool HasMultiplePages => LastPage > 0;

    public int PageSize
    {
        get => _pageSize;
        set
        {
            if (PageSizes.Contains(value) && SetProperty(ref _pageSize, value))
                ShowPage(0);
        }
    }

    public object[] Items
    {
        get => _items;
        private set => SetProperty(ref _items, value);
    }

    public string EmptyMessage
    {
        get => _emptyMessage;
        private set => SetProperty(ref _emptyMessage, value);
    }

    public string RangeLabel => _source.Count == 0
        ? "0 de 0"
        : $"{_page * PageSize + 1:N0}–{_page * PageSize + Items.Length:N0} de {_source.Count:N0}";

    public RelayCommand First { get; }
    public RelayCommand Previous { get; }
    public RelayCommand Next { get; }
    public RelayCommand Last { get; }

    private int LastPage => Math.Max(0, (_source.Count - 1) / PageSize);

    internal void SetItems(IList source, string emptyMessage)
    {
        _source = source;
        EmptyMessage = source.Count == 0 ? emptyMessage : "";
        ShowPage(0);
    }

    private void ShowPage(int page)
    {
        _page = Math.Clamp(page, 0, LastPage);
        var offset = _page * PageSize;
        var slice = new object[Math.Min(PageSize, _source.Count - offset)];
        for (var index = 0; index < slice.Length; index++)
            slice[index] = _source[offset + index]!;

        Items = slice;
        OnPropertyChanged(nameof(RangeLabel));
        OnPropertyChanged(nameof(HasMultiplePages));
        First.NotifyCanExecuteChanged();
        Previous.NotifyCanExecuteChanged();
        Next.NotifyCanExecuteChanged();
        Last.NotifyCanExecuteChanged();
    }
}
