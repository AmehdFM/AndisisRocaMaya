using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Factories;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.ViewModels;

/*
Gestiona consultas y edición de clientes desde la interfaz administrativa.

Atributos:
- _clienteService: Accede al servicio de clientes.
- _searchText: Recibe criterio textual de búsqueda.
- _selectedCustomer: Conserva el cliente actualmente seleccionado.
- _editedCustomer: Conserva datos del cliente editable.
- Customers: Agrupa clientes disponibles para selección.
- CustomerTypes: Ofrece tipos válidos de cliente.

Métodos:
- CustomersViewModel(): Recibe servicios para gestionar clientes.
- LoadAsync(): Carga clientes usando filtro actual.
- New(): Prepara formulario para nuevo cliente.
- Edit(): Copia cliente seleccionado para edición.
- SaveAsync(): Guarda cliente mediante servicio correspondiente.
- RefreshAsync(): Actualiza clientes usando filtro actual.
*/
public partial class CustomersViewModel : ViewModelBase
{
    private readonly IClienteService _clienteService;

    [ObservableProperty]
    private string _searchText = "";

    [ObservableProperty]
    private Cliente? _selectedCustomer;

    [ObservableProperty]
    private Cliente _editedCustomer = ModelFactory.CrearCliente();

    private IReadOnlyList<Cliente> _customerCatalog = [];

    public ObservableCollection<Cliente> Customers { get; } = [];
    public IReadOnlyList<TipoCliente> CustomerTypes { get; } = Enum.GetValues<TipoCliente>();
    internal string? SaveConfirmation { get; private set; }

    /* Recibe servicios para gestionar clientes. */
    public CustomersViewModel(IClienteService customerService, IAutenticacionService authentication)
        : base(authentication)
    {
        _clienteService = customerService;
    }

    internal CustomersViewModel CreateTourPreview(bool isNew)
    {
        var preview = new CustomersViewModel(_clienteService, Authentication);
        if (isNew)
            preview.New();
        else
            preview.Edit(SelectedCustomer ?? Customers.FirstOrDefault() ?? new Cliente
            {
                ClienteID = -1, Nombre = "Cliente de ejemplo", TipoCliente = TipoCliente.Persona
            });
        return preview;
    }

    /* Carga clientes usando filtro actual. */
    [RelayCommand]
    public override Task LoadAsync() => RunAsync(RefreshAsync);

    partial void OnSearchTextChanged(string value) => ApplyCustomerFilter();

    /* Prepara formulario para nuevo cliente. */
    [RelayCommand]
    public void New()
    {
        if (IsBusy) return;
        StatusMessage = "";
        SelectedCustomer = null;
        EditedCustomer = ModelFactory.CrearCliente();
        EditedCustomer.TipoCliente = TipoCliente.Persona;
    }

    /* Copia cliente seleccionado para edición. */
    [RelayCommand]
    public void Edit(Cliente? customer)
    {
        if (IsBusy) return;
        customer ??= SelectedCustomer;
        if (customer is null) return;
        StatusMessage = "";
        SelectedCustomer = customer;
        EditedCustomer = new Cliente
        {
            ClienteID = customer.ClienteID,
            ClienteCodigo = customer.ClienteCodigo,
            TipoCliente = customer.TipoCliente,
            Nombre = customer.Nombre,
            Identificacion = customer.Identificacion,
            Telefono = customer.Telefono
        };
    }

    /* Guarda cliente mediante servicio correspondiente. */
    [RelayCommand]
    public Task SaveAsync() => RunAsync(async () =>
    {
        SaveConfirmation = null;
        if (EditedCustomer.ClienteID != 0 || !Authentication.EsModoEmpleado) RequireManager();
        if (IsManager && EditedCustomer.TipoCliente == TipoCliente.Persona &&
            CustomerFields.IdentificationError(EditedCustomer.Identificacion, isCompany: false, required: true) is { } error)
            throw new ArgumentException(error);
        var isNew = EditedCustomer.ClienteID == 0;
        var saved = isNew ? await _clienteService.CrearAsync(EditedCustomer)
            : await _clienteService.ActualizarAsync(EditedCustomer);
        EditedCustomer = ModelFactory.CrearCliente();
        await RefreshAsync();
        SaveConfirmation = $"El cliente {saved.Nombre} de código {saved.ClienteCodigo} ha sido {(isNew ? "creado" : "actualizado")} con éxito.";
    });

    /* Actualiza clientes usando filtro actual. */
    private async Task RefreshAsync()
    {
        _customerCatalog = await _clienteService.ObtenerTodosAsync();
        ApplyCustomerFilter();
    }

    private void ApplyCustomerFilter()
    {
        var search = SearchText.Trim();
        int? id = int.TryParse(search, out var number) ? number : null;
        ReplaceItems(Customers, _customerCatalog.Where(customer => ClienteService.CoincideConBusqueda(customer, search))
            .OrderByDescending(customer => customer.ClienteID == id));
        SelectedCustomer = null;
    }
}
