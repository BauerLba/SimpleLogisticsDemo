using Microsoft.AspNetCore.Components;
using SimpleLogisticsDemo.Contracts.Orders;
using SimpleLogisticsDemo.Services;

namespace SimpleLogisticsDemo.Pages;

public partial class Orders : ComponentBase
{
    [Inject] public OrdersApiClient Api { get; set; } = default!;

    private List<OrderDto>? orders;
    private bool isBusy;
    private string? message;
    private bool isError;

    private string createDescription = string.Empty;
    private string createDriverName = string.Empty;

    protected override async Task OnInitializedAsync()
    {
        await Load();
    }

    private async Task Load()
    {
        isBusy = true;
        StateHasChanged();
        try
        {
            orders = await Api.GetAllAsync();
        }
        catch (Exception ex)
        {
            isError = true;
            message = $"Fehler beim Laden: {ex.Message}";
        }
        finally
        {
            isBusy = false;
        }
    }

    private async Task CreateOrder()
    {
        isBusy = true;
        isError = false;
        message = null;
        try
        {
            var created = await Api.CreateAsync(new CreateOrderRequest(createDescription, createDriverName));
            if (created is null)
            {
                isError = true;
                message = "Anlegen fehlgeschlagen.";
            }
            else
            {
                message = $"Auftrag {created.Id} erstellt.";
                createDescription = string.Empty;
                createDriverName = string.Empty;
                await Load();
            }
        }
        catch (Exception ex)
        {
            isError = true;
            message = ex.Message;
        }
        finally
        {
            isBusy = false;
        }
    }

    private async Task ChangeStatus(Guid id, OrderStatusDto status)
    {
        try
        {
            var ok = await Api.ChangeStatusAsync(id, new ChangeOrderStatusRequest(status));
            if (!ok)
            {
                isError = true;
                message = "Statusänderung fehlgeschlagen.";
            }
            else
            {
                isError = false;
                message = "Status geändert.";
                await Load();
            }
        }
        catch (Exception ex)
        {
            isError = true;
            message = ex.Message;
        }
    }
}
